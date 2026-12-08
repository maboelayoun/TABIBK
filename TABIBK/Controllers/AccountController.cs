using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using TABIBK.Models;
using TABIBK.Models.Responses;
using TABIBK.Models.ViewModels;

public class AccountController : Controller
{
    private readonly HttpClient _httpClient;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("Api");
    }

   
    
    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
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
            // للتشخيص أثناء التطوير
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Register failed: {(int)response.StatusCode} {error}");

            ModelState.AddModelError(string.Empty, "تعذر إنشاء الحساب، تأكد من البيانات وحاول مرة أخرى");
            return View(model);
        }

        TempData["Success"] = "تم إنشاء الحساب بنجاح، يمكنك تسجيل الدخول الآن";
        TempData["PhoneNumber"] = model.PhoneNumber;
        return RedirectToAction(nameof(VerifyOtp));
    }

    [HttpGet]
    public IActionResult VerifyOtp()
    {
        var phone = TempData["PhoneNumber"] as string;
        if (string.IsNullOrEmpty(phone))
            return RedirectToAction(nameof(Register));

        return View(new VerifyOtpViewModel { PhoneNumber = phone });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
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
        Console.WriteLine(raw);   // أو شوفه بالـ breakpoint
        var result = JsonSerializer.Deserialize<LoginResponse>(raw,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        if (result is null || string.IsNullOrEmpty(result.AccessToken))
        {
            ModelState.AddModelError(string.Empty, "حدث خطأ غير متوقع");
            return View(model);
        }

        await SignInUserAsync(result, model.PhoneNumber);
        return RedirectToAction("Index", "Home");
    }
 
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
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
        await SignInUserAsync(result, model.PhoneNumber);
        return RedirectToAction("Index", "Home");

  
    }

    private async Task SignInUserAsync(LoginResponse result, string phoneNumber)
    {
        var claims = new List<Claim>
    {
        new(ClaimTypes.Name, result.FullName),
        new(ClaimTypes.MobilePhone, phoneNumber)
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
}