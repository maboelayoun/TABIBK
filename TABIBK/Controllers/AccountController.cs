using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using TABIBK.Extensions;
using TABIBK.Models;
using TABIBK.Models.Account;
using TABIBK.Models.Responses;
using TABIBK.Models.ViewModels;
using YourProject.Models.ApiResponses;

public class AccountController : Controller
{
    private readonly HttpClient _httpClient;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("Api");
    }



    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
    RegisterViewModel model,
    string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        var request = new
        {
            FullName = model.FullName,
            PhoneNumber = model.PhoneNumber,
            Password = model.Password,
            Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email
        };

        var response = await _httpClient.PostAsJsonAsync("api/Auth/register", request);

        if (!response.IsSuccessStatusCode)
        {
            var errorResponse =
                await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

            TempData["Error"] = errorResponse?.Message;

            return View(model);
        }

        TempData["Success"] = "تم إنشاء الحساب بنجاح، يمكنك تسجيل الدخول الآن";
        TempData["PhoneNumber"] = model.PhoneNumber;
        return RedirectToAction(nameof(VerifyOtp), new
        {
            returnUrl
        }
       );
    }

    [HttpGet]
    public IActionResult VerifyOtp(string? returnUrl = null)
    {
        var phone = TempData["PhoneNumber"] as string;
        if (string.IsNullOrEmpty(phone))
            return RedirectToAction(nameof(Register));
        ViewData["ReturnUrl"] = returnUrl;
        return View(new VerifyOtpViewModel { PhoneNumber = phone });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    // public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
    public async Task<IActionResult> VerifyOtp(
    VerifyOtpViewModel model,
    string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        var response = await _httpClient.PostAsJsonAsync("api/Auth/verify-otp", new
        {
            PhoneNumber = model.PhoneNumber,
            Code = model.Code
        });

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, "الكود غير صحيح أو منتهي");
            return View(model);
        }

        //var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        var raw = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<LoginResponse>(raw,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        if (result is null || string.IsNullOrEmpty(result.AccessToken))
        {
            ModelState.AddModelError(string.Empty, "حدث خطأ غير متوقع");
            return View(model);
        }

        await SignInUserAsync(result, model.PhoneNumber);
        if (!string.IsNullOrWhiteSpace(returnUrl) &&
             Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

      
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
LoginViewModel model,
string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        // ViewModel → شكل الـ Command اللي الـ API مستنيه
        var request = new
        {
            PhoneNumber = model.PhoneNumber,
            Password = model.Password
        };

        var response = await _httpClient.PostAsJsonAsync("api/Auth/login", request);

        if (!response.IsSuccessStatusCode)
        {
            // للتشخيص أثناء التطوير
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Login failed: {(int)response.StatusCode} {error}");

            ModelState.AddModelError(string.Empty, "رقم الهاتف أو كلمة المرور غير صحيحة");
            return View(model);
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

        if (result is null || string.IsNullOrEmpty(result.AccessToken))
        {
            ModelState.AddModelError(string.Empty, "حدث خطأ غير متوقع، حاول مرة أخرى");
            return View(model);
        }

        // تخزين الـ token
        ViewBag.UserName = result.FullName;
        await SignInUserAsync(result, model.PhoneNumber);



        //return RedirectToAction("Index", "Home");
        // return RedirectToAction("Index", "Admin");
        this.ToastAdded("تم تسجيل الدخول   بنجاح");
        if (!string.IsNullOrWhiteSpace(returnUrl) &&
            Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }


        switch (result.Role)
        {
            case 1: // Admin
                return RedirectToAction(
                    "Index",
                    "Admin");
            //return RedirectToAction(
            // "Index",
            // "Doctor");


            case 2: // Doctor
                return RedirectToAction(
                    "Index",
                    "Doctor");

            case 3: // Patient
            default:
                return RedirectToAction(
                    "Index",
                    "Home");
        }


    }

    private async Task SignInUserAsync(LoginResponse result, string phoneNumber)
    {

        var roleName = result.Role switch
        {
            1 => "Admin",
            2 => "Doctor",
            3 => "Patient",
            _ => throw new Exception("Invalid user role")
        };
        var claims = new List<Claim>
    {
        new(ClaimTypes.Name, result.FullName),
        new(ClaimTypes.MobilePhone, phoneNumber),
       // new(ClaimTypes.Role, result.Role.ToString()),
        new(ClaimTypes.Role, roleName),
        new(ClaimTypes.NameIdentifier, result.UserId.ToString())
    };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var props = new AuthenticationProperties
        {
            IsPersistent = true
        };

        // نخزن الـ token داخل الـ cookie المشفّرة
        props.StoreTokens(new[]
        {
        new AuthenticationToken { Name = "access_token", Value = result.AccessToken }
    });

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            props);
    }

    [HttpPost]
    //[Authorize]
    // [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
    ChangePasswordViewModel model,
    CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        var body = new
        {
            model.CurrentPassword,
            model.NewPassword
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Put,
            "api/Auth/change-password");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        request.Content = JsonContent.Create(body);

        try
        {
            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                this.ToastAdded("تم تغيير كلمة المرور بنجاح.");

                return RedirectToAction(
                    nameof(ChangePassword));
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                this.ToastError(
                    "كلمة المرور الحالية غير صحيحة أو البيانات غير صالحة.");
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                this.ToastError(
                    "انتهت صلاحية الجلسة، يرجى تسجيل الدخول مرة أخرى.");
            }
            else
            {
                this.ToastError(
                    "تعذر تغيير كلمة المرور، يرجى المحاولة مرة أخرى.");
            }
        }
        catch (HttpRequestException)
        {
            this.ToastError(
                "تعذر الاتصال بالخادم، يرجى المحاولة مرة أخرى.");
        }

        // Never repopulate password fields after failure.
        ModelState.Clear();

        return View(new ChangePasswordViewModel());
    }

}