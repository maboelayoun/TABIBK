using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using TABIBK.Extensions;
using TABIBK.Models.Patient;

namespace TABIBK.Controllers;

[Authorize(Roles = "Patient")]
public class PatientProfileController : Controller
{
    private readonly HttpClient _httpClient;

    public PatientProfileController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("Api");
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/patient-profile/me");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            this.ToastError("تعذر تحميل البيانات الشخصية.");
            return RedirectToAction("Index", "Home");
        }

        var model = await response.Content
            .ReadFromJsonAsync<PatientProfileViewModel>(
                cancellationToken: cancellationToken);

        if (model is null)
        {
            this.ToastError("البيانات الشخصية غير متاحة.");
            return RedirectToAction("Index", "Home");
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        PatientProfileViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        var body = new
        {
            model.FullName,
            model.Email,
            model.DateOfBirth,
            model.Gender
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Put,
            "api/patient-profile/me");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        request.Content = JsonContent.Create(body);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            this.ToastError("تعذر تحديث البيانات الشخصية.");
            return View(model);
        }

        // Update the name stored in the authentication cookie.
        var auth = await HttpContext.AuthenticateAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        if (auth.Succeeded && auth.Principal is not null)
        {
            var identity = new ClaimsIdentity(
                auth.Principal.Claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var oldNameClaim = identity.FindFirst(ClaimTypes.Name);

            if (oldNameClaim is not null)
                identity.RemoveClaim(oldNameClaim);

            identity.AddClaim(
                new Claim(ClaimTypes.Name, model.FullName.Trim()));

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                auth.Properties);
        }

        this.ToastAdded("تم تحديث بياناتك الشخصية بنجاح.");

        return RedirectToAction(nameof(Index));
    }
}