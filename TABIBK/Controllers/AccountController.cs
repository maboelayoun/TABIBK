using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Globalization;
using System.Security.Claims;
using TABIBK.Application.Features.Authentication;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;
using TABIBK.Models;

namespace TABIBK.Controllers;

[AutoValidateAntiforgeryToken]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class AccountController(AccountService accounts) : Controller
{
    public const string PendingScheme = "TABIBK.PendingAccount";
    public const string VerifiedEmailClaim = "tabibk:verified-email";
    private const string RememberMeClaim = "tabibk:remember-me";

    [HttpGet("account/login")]
    public IActionResult Login() => User.Identity?.IsAuthenticated == true
        ? RedirectToAction("Index", "Home")
        : View(new LoginAccountInput());

    [HttpPost("account/login")]
    [EnableRateLimiting("account")]
    public async Task<IActionResult> Login(LoginAccountInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(input);
        var result = await accounts.LoginAsync(input.PhoneNumber, input.Password, cancellationToken);
        if (result.User is null)
        {
            ModelState.AddModelError(string.Empty, Message(result.Error));
            return View(input);
        }

        return await SignInAccountAsync(result.User, input.RememberMe);
    }

    [HttpGet("account/register")]
    public IActionResult Register() => User.Identity?.IsAuthenticated == true
        ? RedirectToAction("Index", "Home")
        : View(new RegisterAccountInput());

    [HttpPost("account/register")]
    [EnableRateLimiting("account")]
    public async Task<IActionResult> Register(RegisterAccountInput input, CancellationToken cancellationToken)
    {
        if (!input.AcceptTerms)
        {
            ModelState.AddModelError(nameof(input.AcceptTerms), "وافق على الشروط والأحكام وسياسة الخصوصية للمتابعة.");
        }

        ValidatePhone(input.PhoneNumber);
        if (!ModelState.IsValid) return View(input);

        var result = await accounts.RegisterAsync(input.FullName, input.PhoneNumber, input.Password, input.Email, cancellationToken);
        if (result.Challenge is not null) return await OpenChallengeAsync(result);

        AddAccountError(result.Error);
        return View(input);
    }

    [HttpGet("account/login/code")]
    public IActionResult CodeLogin() => User.Identity?.IsAuthenticated == true
        ? RedirectToAction("Index", "Home")
        : View(new EmailAccountInput());

    [HttpPost("account/login/code")]
    [EnableRateLimiting("account")]
    public async Task<IActionResult> CodeLogin(EmailAccountInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(input);

        var result = await accounts.StartCodeLoginAsync(input.Email, cancellationToken);
        if (result.Challenge is not null) return await OpenChallengeAsync(result);
        AddAccountError(result.Error == AccountError.InvalidCredentials ? AccountError.DeliveryUnavailable : result.Error);
        return View(input);
    }

    [HttpGet("account/verify-phone")]
    public IActionResult PreviousVerification() => RedirectToAction(nameof(VerifyEmail));

    [HttpGet("account/verify-email")]
    public async Task<IActionResult> VerifyEmail(CancellationToken cancellationToken)
    {
        var id = await GetPendingIdAsync();
        return await VerificationPageAsync(id, cancellationToken);
    }

    [HttpPost("account/verify-email")]
    [EnableRateLimiting("account")]
    public async Task<IActionResult> VerifyEmail([FromForm] string? code, CancellationToken cancellationToken)
    {
        var pending = (await HttpContext.AuthenticateAsync(PendingScheme)).Principal;
        var id = GetId(pending);
        if (id is null) return RedirectToAction(nameof(Register));

        var result = await accounts.VerifyEmailCodeAsync(id.Value, code, cancellationToken);
        if (result.User is not null)
        {
            return await SignInAccountAsync(result.User, pending!.HasClaim(RememberMeClaim, "true"));
        }

        ModelState.AddModelError("Code", Message(result.Error));
        return await VerificationPageAsync(id, cancellationToken);
    }

    [HttpPost("account/verify-email/resend")]
    [EnableRateLimiting("account")]
    public async Task<IActionResult> ResendEmail(CancellationToken cancellationToken)
    {
        var pending = (await HttpContext.AuthenticateAsync(PendingScheme)).Principal;
        var id = GetId(pending);
        if (id is null) return RedirectToAction(nameof(Register));

        var result = await accounts.ResendEmailCodeAsync(id.Value, cancellationToken);
        if (result.Challenge is not null)
        {
            return await OpenChallengeAsync(result, "تم إرسال رمز تحقق جديد.", pending!.HasClaim(RememberMeClaim, "true"));
        }

        ModelState.AddModelError(string.Empty, Message(result.Error));
        return await VerificationPageAsync(id, cancellationToken);
    }

    [HttpGet("account/verify-email/change")]
    public async Task<IActionResult> ChangeEmail(CancellationToken cancellationToken)
    {
        var id = await GetPendingIdAsync();
        if (id is null) return RedirectToAction(nameof(Register));
        var challenge = await accounts.GetEmailChallengeAsync(id.Value, cancellationToken);
        return challenge?.Purpose switch
        {
            OtpPurpose.EmailRegistration or OtpPurpose.EmailEnrollment => View(new EmailAccountInput()),
            OtpPurpose.EmailLogin => RedirectToAction(nameof(CodeLogin)),
            _ => RedirectToAction(nameof(Register))
        };
    }

    [HttpPost("account/verify-email/change")]
    [EnableRateLimiting("account")]
    public async Task<IActionResult> ChangeEmail(EmailAccountInput input, CancellationToken cancellationToken)
    {
        var pending = (await HttpContext.AuthenticateAsync(PendingScheme)).Principal;
        var id = GetId(pending);
        if (id is null) return RedirectToAction(nameof(Register));

        if (!ModelState.IsValid) return View(input);
        var result = await accounts.ChangeEmailAsync(id.Value, input.Email, cancellationToken);
        if (result.Challenge is not null)
        {
            return await OpenChallengeAsync(result, "تم تحديث البريد الإلكتروني وإرسال رمز جديد.",
                pending!.HasClaim(RememberMeClaim, "true"));
        }
        if (result.Error == AccountError.InvalidChallenge) return RedirectToAction(nameof(Register));
        if (result.Error == AccountError.InvalidInput)
        {
            ModelState.AddModelError(nameof(input.Email), "أدخل بريداً إلكترونياً مختلفاً.");
        }
        else
        {
            AddAccountError(result.Error);
        }
        return View(input);
    }

    [Authorize]
    [HttpGet("account/email")]
    public IActionResult EnrollEmail() => User.HasClaim(VerifiedEmailClaim, "true")
        ? RedirectToAction("Index", "Home")
        : View(new EmailAccountInput());

    [Authorize]
    [EnableRateLimiting("account")]
    [HttpPost("account/email")]
    public async Task<IActionResult> EnrollEmail(EmailAccountInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(input);
        var session = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        var userId = GetId(session.Principal);
        if (userId is null) return Challenge();

        var result = await accounts.StartEmailEnrollmentAsync(userId.Value, input.Email, cancellationToken);
        if (result.Challenge is not null)
        {
            return await OpenChallengeAsync(result, rememberMe: session.Properties?.IsPersistent == true);
        }

        AddAccountError(result.Error);
        return View(input);
    }

    [HttpPost("account/logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignOutAsync(PendingScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task<IActionResult> VerificationPageAsync(int? id, CancellationToken cancellationToken)
    {
        var challenge = id.HasValue ? await accounts.GetEmailChallengeAsync(id.Value, cancellationToken) : null;
        if (challenge is null)
        {
            await HttpContext.SignOutAsync(PendingScheme);
            TempData["AccountError"] = "انتهت جلسة التحقق. أدخل بياناتك مرة أخرى.";
            return RedirectToAction(nameof(Register));
        }
        var separator = challenge.Email.LastIndexOf('@');
        var maskedEmail = $"{challenge.Email[0]}•••{challenge.Email[separator..]}";
        return View("VerifyEmail", new VerifyAccountViewModel(maskedEmail, challenge.Purpose, challenge.ResendAt));
    }

    private async Task<IActionResult> OpenChallengeAsync(AccountResult result, string? success = null, bool rememberMe = false)
    {
        var challenge = result.Challenge!;
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, challenge.Id.ToString(CultureInfo.InvariantCulture))], PendingScheme);
        if (rememberMe) identity.AddClaim(new Claim(RememberMeClaim, "true"));
        await HttpContext.SignInAsync(PendingScheme, new ClaimsPrincipal(identity));
        if (result.Error != AccountError.None) TempData["AccountError"] = Message(result.Error);
        else if (success is not null) TempData["AccountNotice"] = success;
        return RedirectToAction(nameof(VerifyEmail));
    }

    private async Task<int?> GetPendingIdAsync() =>
        GetId((await HttpContext.AuthenticateAsync(PendingScheme)).Principal);

    private static int? GetId(ClaimsPrincipal? principal) =>
        int.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), NumberStyles.None,
            CultureInfo.InvariantCulture, out var id) ? id : null;

    private async Task<IActionResult> SignInAccountAsync(User user, bool rememberMe)
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        ], CookieAuthenticationDefaults.AuthenticationScheme);
        if (user.IsEmailVerified) identity.AddClaim(new Claim(VerifiedEmailClaim, "true"));
        await HttpContext.SignOutAsync(PendingScheme);
        var properties = new AuthenticationProperties { IsPersistent = rememberMe };
        if (rememberMe) properties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), properties);
        return RedirectToAction("Index", "Home");
    }

    private void ValidatePhone(string? phone)
    {
        if (!string.IsNullOrWhiteSpace(phone) && PhoneNumber.NormalizeEgyptianMobile(phone) is null)
        {
            ModelState.AddModelError(nameof(PhoneAccountInput.PhoneNumber), "أدخل رقم هاتف محمول مصرياً صحيحاً.");
        }
    }

    private void AddAccountError(AccountError error) => ModelState.AddModelError(
        error switch
        {
            AccountError.PhoneInUse => nameof(PhoneAccountInput.PhoneNumber),
            AccountError.EmailInUse => nameof(EmailAccountInput.Email),
            _ => string.Empty
        }, Message(error));

    private static string Message(AccountError error) => error switch
    {
        AccountError.InvalidInput => "راجع البيانات المدخلة وحاول مرة أخرى.",
        AccountError.PhoneInUse => "رقم الهاتف مستخدم بالفعل.",
        AccountError.EmailInUse => "البريد الإلكتروني مستخدم بالفعل.",
        AccountError.InvalidCredentials => "رقم الهاتف أو كلمة المرور غير صحيحة.",
        AccountError.InvalidCode => "أدخل رمز التحقق الصحيح المكوّن من ٦ أرقام.",
        AccountError.InvalidChallenge => "انتهت جلسة التحقق. ابدأ مرة أخرى.",
        AccountError.ExpiredCode => "انتهت صلاحية الرمز. اطلب رمزاً جديداً.",
        AccountError.AttemptsExhausted => "انتهت محاولات إدخال هذا الرمز. اطلب رمزاً جديداً.",
        AccountError.TooManyRequests => "تم طلب رموز تحقق مؤخراً. انتظر قليلاً ثم حاول مجدداً.",
        AccountError.DeliveryUnavailable => "تعذّر إرسال رمز التحقق. يمكنك المحاولة مرة أخرى.",
        _ => "لم تكتمل العملية. حاول مرة أخرى."
    };
}
