using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using TABIBK.Models;
using TABIBK.Services;

namespace TABIBK.Controllers;

[AutoValidateAntiforgeryToken]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class AccountController(AccountApiClient accounts) : Controller
{
    public const string PendingScheme = "TABIBK.PendingAccount";

    [HttpGet("account/login")]
    public IActionResult Login() => User.Identity?.IsAuthenticated == true
        ? RedirectToAction("Index", "Home")
        : View(new LoginAccountInput { Email = TempData["VerifiedEmail"] as string });

    [HttpPost("account/login")]
    [EnableRateLimiting("account")]
    public async Task<IActionResult> Login(LoginAccountInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(input);

        var email = input.Email!.Trim();
        var response = await accounts.LoginAsync(email, input.Password!, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        if (response is null || string.IsNullOrWhiteSpace(response.AccessToken) || response.ExpiresAt <= now)
        {
            ModelState.AddModelError(string.Empty, "تعذّر تسجيل الدخول. راجع بريدك الإلكتروني وكلمة المرور وحاول مرة أخرى.");
            return View(input);
        }

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, email)], CookieAuthenticationDefaults.AuthenticationScheme);
        var sessionLimit = now.Add(input.RememberMe ? TimeSpan.FromDays(14) : TimeSpan.FromHours(8));
        await HttpContext.SignOutAsync(PendingScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = input.RememberMe,
                ExpiresUtc = response.ExpiresAt < sessionLimit ? response.ExpiresAt : sessionLimit
            });
        return RedirectToAction("Index", "Home");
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

        var phone = PhoneNumber.NormalizeEgyptianMobile(input.PhoneNumber);
        if (!string.IsNullOrWhiteSpace(input.PhoneNumber) && phone is null)
        {
            ModelState.AddModelError(nameof(input.PhoneNumber), "أدخل رقم هاتف محمول مصرياً صحيحاً.");
        }
        if (!ModelState.IsValid) return View(input);

        var email = input.Email!.Trim();
        if (!await accounts.RegisterAsync(input.FullName!.Trim(), phone!, email, input.Password!, cancellationToken))
        {
            ModelState.AddModelError(string.Empty, "تعذّر إنشاء الحساب. راجع البيانات المدخلة وحاول مرة أخرى.");
            return View(input);
        }

        var pending = new ClaimsIdentity([new Claim(ClaimTypes.Email, email)], PendingScheme);
        await HttpContext.SignInAsync(PendingScheme, new ClaimsPrincipal(pending));
        return RedirectToAction(nameof(VerifyEmail));
    }

    [HttpGet("account/verify-phone")]
    public IActionResult PreviousVerification() => RedirectToAction(nameof(VerifyEmail));

    [HttpGet("account/verify-email")]
    public async Task<IActionResult> VerifyEmail()
    {
        var email = await GetPendingEmailAsync();
        return email is null ? RestartRegistration() : VerificationPage(email);
    }

    [HttpPost("account/verify-email")]
    [EnableRateLimiting("account")]
    public async Task<IActionResult> VerifyEmail([FromForm] string? code, CancellationToken cancellationToken)
    {
        var email = await GetPendingEmailAsync();
        if (email is null) return RestartRegistration();

        var digits = code is { Length: <= 16 } ? PhoneNumber.NormalizeDigits(code.Trim()) : string.Empty;
        if (digits.Length != 6 || !digits.All(char.IsAsciiDigit))
        {
            ModelState.AddModelError("Code", "أدخل رمز التحقق المكوّن من ٦ أرقام.");
            return VerificationPage(email);
        }

        if (!await accounts.VerifyAsync(email, digits, cancellationToken))
        {
            ModelState.AddModelError("Code", "تعذّر تأكيد البريد الإلكتروني. تأكّد من الرمز وصلاحيته وحاول مرة أخرى.");
            return VerificationPage(email);
        }

        await HttpContext.SignOutAsync(PendingScheme);
        TempData["VerifiedEmail"] = email;
        TempData["AccountNotice"] = "تم تأكيد بريدك الإلكتروني. سجّل الدخول للمتابعة.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost("account/logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignOutAsync(PendingScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task<string?> GetPendingEmailAsync() =>
        (await HttpContext.AuthenticateAsync(PendingScheme)).Principal?.FindFirstValue(ClaimTypes.Email);

    private IActionResult RestartRegistration()
    {
        TempData["AccountError"] = "ابدأ التسجيل لتأكيد بريدك الإلكتروني.";
        return RedirectToAction(nameof(Register));
    }

    private ViewResult VerificationPage(string email)
    {
        var separator = email.LastIndexOf('@');
        return View("VerifyEmail", new VerifyAccountViewModel($"{email[0]}•••{email[separator..]}"));
    }
}
