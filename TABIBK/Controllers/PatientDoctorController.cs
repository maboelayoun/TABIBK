using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
using TABIBK.Models.Patient;

namespace TABIBK.Controllers;

[AllowAnonymous]
public class PatientDoctorController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PatientDoctorController> _logger;

    public PatientDoctorController(
        IHttpClientFactory httpClientFactory,
        ILogger<PatientDoctorController> logger)
    {
        _httpClient = httpClientFactory.CreateClient("Api");
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Details(
        int id,
        int clinicId,
        CancellationToken cancellationToken)
    {
        if (id <= 0 || clinicId <= 0)
            return BadRequest();

        try
        {
            using var response = await _httpClient.GetAsync(
                $"api/patient-clinics/{clinicId}",
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Clinic API returned {StatusCode} for clinic {ClinicId}",
                    response.StatusCode,
                    clinicId);

                return StatusCode(502, "تعذر تحميل بيانات العيادة.");
            }

            var clinic = await response.Content
                .ReadFromJsonAsync<PatientClinicDetailsViewModel>(
                    cancellationToken: cancellationToken);

            if (clinic is null || clinic.DoctorId != id)
                return NotFound();

            return View(clinic);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(
                ex,
                "Failed to load clinic {ClinicId}",
                clinicId);

            return StatusCode(502, "تعذر الاتصال بخدمة العيادات.");
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> AvailableSlots(
      int clinicId,
      DateOnly date,
      CancellationToken cancellationToken)
    {
        if (clinicId <= 0 || date == default)
            return BadRequest();

        var apiUrl =
            $"api/patient-clinics/{clinicId}/available-slots?date={date:yyyy-MM-dd}";

        _logger.LogInformation(
            "Calling AvailableSlots API: {Url}",
            new Uri(_httpClient.BaseAddress!, apiUrl));

        using var response = await _httpClient.GetAsync(
            apiUrl,
            cancellationToken);

        var body = await response.Content.ReadAsStringAsync(
            cancellationToken);

        _logger.LogInformation(
            "AvailableSlots Response: {StatusCode}, Body: {Body}",
            (int)response.StatusCode,
            body);

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode, new
            {
                message = "تعذر تحميل المواعيد",
                apiStatus = (int)response.StatusCode
            });
        }

        return Content(body, "application/json");
    }
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> NextAvailable(
      int clinicId,
      CancellationToken cancellationToken)
    {
        if (clinicId <= 0)
            return BadRequest("Invalid clinic ID.");

        try
        {
            using var response = await _httpClient.GetAsync(
                $"api/patient-clinics/{clinicId}/next-available",
                cancellationToken);

            var body = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "NextAvailable API failed. ClinicId={ClinicId}, Status={Status}, Body={Body}",
                    clinicId,
                    (int)response.StatusCode,
                    body);

                return StatusCode(
                    (int)response.StatusCode,
                    new { message = "تعذر تحميل أقرب موعد متاح." });
            }

            return Content(body, "application/json");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "NextAvailable connection failed");

            return StatusCode(502, new
            {
                message = "تعذر الاتصال بخدمة المواعيد."
            });
        }
    }
}