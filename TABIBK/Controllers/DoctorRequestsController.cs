using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TABIBK.Models.Admin;
using TABIBK.Models.DoctorRequests;

namespace TABIBK.Controllers;

[AllowAnonymous]
public class DoctorRequestsController : Controller
{
    private readonly HttpClient _httpClient;

    public DoctorRequestsController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient("Api");
    }

    // ===== 1) تسجيل الدكتور =====
    [HttpGet]
    public async Task<IActionResult> Join() =>
        View(await LoadSpecializationsAsync(new JoinDoctorViewModel()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(JoinDoctorViewModel model)
    {
        if (!ModelState.IsValid)
            return View(await LoadSpecializationsAsync(model));

        try
        {
            using var content = new MultipartFormDataContent();

            // Doctor Information
            content.Add(
                new StringContent(model.FullName),
                "FullName");

            content.Add(
                new StringContent(model.PhoneNumber),
                "PhoneNumber");

            content.Add(
                new StringContent(model.Email),
                "Email");

            content.Add(
                new StringContent(model.SpecializationId.ToString()),
                "SpecializationId");

            content.Add(
                new StringContent(model.City),
                "City");

            content.Add(
                new StringContent(model.ProfessionalTitle),
                "ProfessionalTitle");

            content.Add(
                new StringContent(model.YearsOfExperience.ToString()),
                "YearsOfExperience");

            // Personal Photo
            if (model.PersonalPhoto is { Length: > 0 })
            {
                var photoContent = new StreamContent(
                    model.PersonalPhoto.OpenReadStream());

                photoContent.Headers.ContentType =
                    new MediaTypeHeaderValue(
                        model.PersonalPhoto.ContentType);

                content.Add(
                    photoContent,
                    "PersonalPhotoPath",
                    model.PersonalPhoto.FileName);
            }

            // Medical License
            if (model.LicenseFile is { Length: > 0 })
            {
                var licenseContent = new StreamContent(
                    model.LicenseFile.OpenReadStream());

                licenseContent.Headers.ContentType =
                    new MediaTypeHeaderValue(
                        model.LicenseFile.ContentType);

                content.Add(
                    licenseContent,
                    "LicenseFilePath",
                    model.LicenseFile.FileName);
            }

            // Send Request To API
            var response = await _httpClient.PostAsync(
                "api/doctor-requests",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Join failed: {(int)response.StatusCode} {body}");

                ModelState.AddModelError(string.Empty,
                    response.StatusCode == HttpStatusCode.Conflict
                        ? "هذا البريد أو رقم الهاتف مسجّل بالفعل"
                        : "تعذر إرسال الطلب، تأكد من البيانات وحاول مرة أخرى");
                return View(await LoadSpecializationsAsync(model));
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Join exception: {ex.Message}");
            ModelState.AddModelError(string.Empty, "تعذر الاتصال بالسيرفر، حاول لاحقاً");
            return View(await LoadSpecializationsAsync(model));
        }

        TempData["DoctorEmail"] = model.Email;
        TempData["PhoneNumber"] = model.PhoneNumber;
        return RedirectToAction(nameof(VerifyOtp));
    }


 

    // ===== 2) رمز التحقق (يوصل على الإيميل) =====
    [HttpGet]
    public IActionResult VerifyOtp()
    {
        var email = TempData.Peek("DoctorEmail") as string;
        var phone = TempData.Peek("PhoneNumber") as string;
        if (string.IsNullOrEmpty(phone))
            return RedirectToAction(nameof(Join));

        return View(new VerifyDoctorOtpViewModel { Email = email,PhoneNumber=phone });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyOtp(VerifyDoctorOtpViewModel model)
    {
        model.PhoneNumber = TempData["PhoneNumber"] as string;
        if (!ModelState.IsValid)
            return View(model);

        //var Phone = TempData["PhoneNumber"] as string;

        using var content = new MultipartFormDataContent();

        // Doctor Information
        content.Add(
            new StringContent(model.Email),
            "Email");
        content.Add(
        new StringContent(model.PhoneNumber),
       "PhoneNumber");

        content.Add(
           new StringContent(model.Otp),
           "Otp");

        // ⚠️ شكل الـ body افتراضي: { email, code }، طابقه مع الـ Swagger
        //var response = await _httpClient.PostAsJsonAsync("api/doctor-requests/verify-otp", new
        //{
        //    Email = model.Email,
        //    Code = model.Code
        //});
        var response = await _httpClient.PostAsync(
              "api/doctor-requests/verify-otp",
              content);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"VerifyOtp failed: {(int)response.StatusCode} {body}");
            ModelState.AddModelError(string.Empty, "رمز التحقق غير صحيح أو منتهي");
            return View(model);
        }

        TempData.Remove("DoctorEmail");
        return RedirectToAction(nameof(Submitted));
    }

    // ===== 3) تم استلام الطلب =====
    public IActionResult Submitted() => View();

    // ===== مساعد: تحميل التخصصات للـ dropdown =====
    private async Task<JoinDoctorViewModel> LoadSpecializationsAsync(JoinDoctorViewModel model)
    {
        try
        {
            model.Specializations =
                await _httpClient.GetFromJsonAsync<List<SpecializationViewModel>>("api/Specializations") ?? new();
        }
        catch (HttpRequestException)
        {
            model.Specializations = new();
        }
        return model;
    }
}
