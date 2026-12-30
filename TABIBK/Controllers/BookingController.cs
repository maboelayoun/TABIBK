using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;
using TABIBK.Extensions;
using TABIBK.Models.Bookings;
using TABIBK.Models.Common;
using TABIBK.Models.Patient;

namespace TABIBK.Controllers;

[Authorize]
public class BookingController : Controller
{
    private readonly HttpClient _httpClient;

    public BookingController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("Api");
    }
    [HttpGet]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> Continue(
      int doctorId,
      int clinicId,
      DateOnly date,
      TimeOnly startTime,
      TimeOnly endTime)
    {
        if (doctorId <= 0 ||
            clinicId <= 0 ||
            date == default ||
            endTime <= startTime)
        {
            return BadRequest();
        }

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Patients/my");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode);

        var patients = await response.Content
            .ReadFromJsonAsync<List<MyPatientViewModel>>() ?? new();

        var model = new BookingContinueViewModel
        {
            DoctorId = doctorId,
            ClinicId = clinicId,
            Date = date,
            StartTime = startTime,
            EndTime = endTime,

            // اسم صاحب الحساب المسجل دخوله
            AccountOwnerName = User.Identity?.Name ?? string.Empty,

            Patients = patients
        };

        return View(model);
    }
    [HttpPost]
    [Authorize(Roles = "Patient")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(
    BookingReviewViewModel model)
    {
        if (model.DoctorId <= 0 ||
            model.ClinicId <= 0 ||
            model.Date == default ||
            model.EndTime <= model.StartTime ||
            string.IsNullOrWhiteSpace(model.PatientSelection))
        {
            return BadRequest("بيانات الحجز غير صحيحة.");
        }

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        // 1. Get patients belonging to current user
        using var patientsRequest = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Patients/my");

        patientsRequest.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var patientsResponse =
            await _httpClient.SendAsync(patientsRequest);

        if (!patientsResponse.IsSuccessStatusCode)
            return StatusCode(502, "تعذر تحميل بيانات المرضى.");

        var patients = await patientsResponse.Content
            .ReadFromJsonAsync<List<MyPatientViewModel>>() ?? new();

        // 2. Validate selected patient
        if (model.PatientSelection == "self")
        {
            // Account owner has no Patient record yet.
            // Patient record will be created safely during booking confirmation.
            model.PatientName = User.Identity?.Name ?? string.Empty;

            if (string.IsNullOrWhiteSpace(model.PatientName))
                return BadRequest("تعذر تحديد صاحب الحساب.");
        }
        else
        {
            if (!int.TryParse(model.PatientSelection, out var patientId))
                return BadRequest("اختيار المريض غير صحيح.");

            var selectedPatient = patients
                .FirstOrDefault(p => p.Id == patientId);

            if (selectedPatient is null)
                return Forbid();

            model.PatientId = selectedPatient.Id;
            model.PatientName = selectedPatient.FullName;
        }

        // 3. Load clinic details
        using var clinicResponse = await _httpClient.GetAsync(
            $"api/patient-clinics/{model.ClinicId}");

        if (clinicResponse.StatusCode == HttpStatusCode.NotFound)
            return NotFound("العيادة غير متاحة.");

        if (!clinicResponse.IsSuccessStatusCode)
            return StatusCode(502, "تعذر تحميل بيانات العيادة.");

        var clinic = await clinicResponse.Content
            .ReadFromJsonAsync<PatientClinicDetailsViewModel>();

        if (clinic is null || clinic.DoctorId != model.DoctorId)
            return BadRequest("الطبيب والعيادة غير متطابقين.");

        model.DoctorName = clinic.DoctorName;
        model.ClinicName = clinic.ClinicName;
        model.ClinicAddress = clinic.ClinicAddress;
        model.ConsultationFee = clinic.ConsultationFee;

        // 4. Check selected hourly slot is still available
        var date = model.Date.ToString("yyyy-MM-dd");

        using var slotsResponse = await _httpClient.GetAsync(
            $"api/patient-clinics/{model.ClinicId}/available-slots?date={date}");

        if (!slotsResponse.IsSuccessStatusCode)
            return StatusCode(502, "تعذر التحقق من المواعيد.");

        var availability = await slotsResponse.Content
            .ReadFromJsonAsync<AvailableSlotsViewModel>();

        var selectedSlot = availability?.Slots.FirstOrDefault(s =>
            s.StartTime == model.StartTime &&
            s.EndTime == model.EndTime &&
            s.IsAvailable);

        if (selectedSlot is null)
        {
            TempData["Error"] =
                "الفترة المختارة لم تعد متاحة. اختر فترة أخرى.";

            return RedirectToAction(
                "Details",
                "PatientDoctor",
                new
                {
                    id = model.DoctorId,
                    clinicId = model.ClinicId
                });
        }

        return View(model);
    }
    [HttpPost]
    [Authorize(Roles = "Patient")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPatient(
    [FromBody] AddBookingPatientViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.FullName))
            return BadRequest(new
            {
                message = "اسم المريض مطلوب"
            });

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Unauthorized();

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "api/Patients/my");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        request.Content = JsonContent.Create(model);

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            this.ToastError("تعذر    اضافة المريض");
            return StatusCode((int)response.StatusCode, new
            {
                message = "تعذر إضافة المريض"
            });
        }

        var result = await response.Content
            .ReadFromJsonAsync<AddPatientResponse>();

        if (result is null || result.PatientId <= 0)
            return StatusCode(502);
        this.ToastSuccess("تم اضافة المريض بنجاح ");
        return Ok(new
        {
            id = result.PatientId,
            fullName = model.FullName.Trim()
        });
    }

    [HttpPost]
    [Authorize(Roles = "Patient")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(
    ConfirmBookingViewModel model)
    {
        if (model.DoctorId <= 0 ||
            model.ClinicId <= 0 ||
            model.Date == default ||
            model.EndTime <= model.StartTime)
        {
            return BadRequest("بيانات الحجز غير صحيحة.");
        }

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "api/Bookings/confirm");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        request.Content = JsonContent.Create(model);

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] =
                "تعذر تأكيد الحجز. ربما اكتملت الفترة المختارة.";
            this.ToastError("تعذر تأكيد الحجز. ربما اكتملت الفترة المختارة.");
            return RedirectToAction(
                "Details",
                "PatientDoctor",
                new
                {
                    id = model.DoctorId,
                    clinicId = model.ClinicId
                });
        }

        var result = await response.Content
     .ReadFromJsonAsync<ConfirmBookingResultViewModel>();

        if (result is null)
            return StatusCode(502);

        // Get doctor and clinic details
        try
        {
            var clinic = await _httpClient
                .GetFromJsonAsync<PatientClinicDetailsViewModel>(
                    $"api/patient-clinics/{result.ClinicId}");

            if (clinic is not null &&
                clinic.DoctorId == model.DoctorId)
            {
                result.DoctorName = clinic.DoctorName;
                result.DoctorImageUrl = clinic.DoctorImageUrl;
                result.SpecializationName = clinic.SpecializationName;

                result.ClinicName = clinic.ClinicName;
                result.ClinicAddress = clinic.ClinicAddress;

                result.GovernorateName = clinic.GovernorateName;
                result.DistrictName = clinic.DistrictName;
                result.VillageName = clinic.VillageName;

                result.ConsultationFee = clinic.ConsultationFee;

                result.Latitude = clinic.Latitude;
                result.Longitude = clinic.Longitude;
            }
        }
        catch (HttpRequestException)
        {
            // Booking already succeeded.
            // Don't fail the confirmation page if clinic details are unavailable.
        }
        this.ToastSuccess("تم تأكيد الحجز بنجاح");
        return RedirectToAction(
    "Receipt",
    new { id = result.AppointmentId });
    }

    [HttpGet]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    public async Task<IActionResult> MyBookings(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = pageSize is 10 or 20 or 50 ? pageSize : 10;

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/Bookings/my?page={page}&pageSize={pageSize}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            this.ToastError("تعذر تحميل الحجوزات، حاول مرة أخرى.");

            return View(new PagedResult<BookingListItemViewModel>
            {
                Page = page,
                PageSize = pageSize
            });
        }

        var result = await response.Content
            .ReadFromJsonAsync<PagedResult<BookingListItemViewModel>>(
                cancellationToken: cancellationToken);

        return View(result ?? new PagedResult<BookingListItemViewModel>());
    }


    [HttpGet]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    public async Task<IActionResult> Receipt(
    int id,
    CancellationToken cancellationToken)
    {
        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/Bookings/{id}/receipt");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            this.ToastError("الإيصال غير موجود أو ليس لديك صلاحية لعرضه.");
            return RedirectToAction(nameof(MyBookings));
        }

        if (!response.IsSuccessStatusCode)
        {
            this.ToastError("تعذر تحميل إيصال الحجز.");
            return RedirectToAction(nameof(MyBookings));
        }

        var receipt = await response.Content
            .ReadFromJsonAsync<ConfirmBookingResultViewModel>(
                cancellationToken: cancellationToken);

        if (receipt is null)
        {
            this.ToastError("تعذر قراءة بيانات الإيصال.");
            return RedirectToAction(nameof(MyBookings));
        }

        return View("Success", receipt);
    }
    [HttpPost]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(
    int id,
    int page = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = pageSize is 5 or 10 or 20 or 50
            ? pageSize
            : 10;

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        using var request = new HttpRequestMessage(
            HttpMethod.Put,
            $"api/Bookings/{id}/cancel");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        try
        {
            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                this.ToastAdded("تم إلغاء الحجز بنجاح.");
            }
            else if (response.StatusCode == HttpStatusCode.Conflict)
            {
                this.ToastError(
                    "لا يمكن إلغاء هذا الحجز في حالته الحالية.");
            }
            else if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                this.ToastError(
                    "ليس لديك صلاحية لإلغاء هذا الحجز.");
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                this.ToastError("الحجز غير موجود.");
            }
            else
            {
                this.ToastError(
                    "تعذر إلغاء الحجز، يرجى المحاولة مرة أخرى.");
            }
        }
        catch (HttpRequestException)
        {
            this.ToastError(
                "تعذر الاتصال بالخادم، يرجى المحاولة مرة أخرى.");
        }

        return RedirectToAction(
            nameof(MyBookings),
            new { page, pageSize });
    }
    [HttpGet]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    public async Task<IActionResult> Reschedule(
    int id,
    int page = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
    {
        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/Bookings/{id}/receipt");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            this.ToastError("تعذر تحميل بيانات الحجز.");
            return RedirectToAction(nameof(MyBookings), new { page, pageSize });
        }

        var receipt = await response.Content
            .ReadFromJsonAsync<ConfirmBookingResultViewModel>(
                cancellationToken: cancellationToken);

        if (receipt is null)
        {
            this.ToastError("بيانات الحجز غير متاحة.");
            return RedirectToAction(nameof(MyBookings), new { page, pageSize });
        }

        var model = new RescheduleBookingViewModel
        {
            AppointmentId = receipt.AppointmentId,
            ClinicId = receipt.ClinicId,

            DoctorName = receipt.DoctorName,
            ClinicName = receipt.ClinicName,
            PatientName = receipt.PatientName,

            CurrentDate = receipt.Date,
            CurrentStartTime = receipt.StartTime,
            CurrentEndTime = receipt.EndTime,

            NewDate = receipt.Date,
            NewStartTime = receipt.StartTime,
            NewEndTime = receipt.EndTime,

            Page = page,
            PageSize = pageSize
        };

        return View(model);
    }
    [HttpGet]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    public async Task<IActionResult> RescheduleSlots(
        int clinicId,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        if (clinicId <= 0 || date == default)
            return BadRequest(new
            {
                message = "بيانات البحث عن المواعيد غير صحيحة."
            });

        using var response = await _httpClient.GetAsync(
            $"api/patient-clinics/{clinicId}/available-slots?date={date:yyyy-MM-dd}",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            return StatusCode(502, new
            {
                message = "تعذر تحميل المواعيد المتاحة."
            });

        var slots = await response.Content
            .ReadFromJsonAsync<AvailableSlotsResponseViewModel>(
                cancellationToken: cancellationToken);

        return Json(slots ?? new AvailableSlotsResponseViewModel());
    }

    [HttpPost]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reschedule(
    RescheduleBookingViewModel model,
    CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid ||
            model.AppointmentId <= 0 ||
            model.NewDate == default ||
            model.NewStartTime >= model.NewEndTime)
        {
            this.ToastError("يرجى اختيار موعد صحيح.");

            return RedirectToAction(
                nameof(Reschedule),
                new
                {
                    id = model.AppointmentId,
                    page = model.Page,
                    pageSize = model.PageSize
                });
        }

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        var body = new
        {
            model.NewDate,
            model.NewStartTime,
            model.NewEndTime
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Put,
            $"api/Bookings/{model.AppointmentId}/reschedule");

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
                this.ToastAdded("تم تعديل موعد الحجز بنجاح.");

                return RedirectToAction(
                    nameof(MyBookings),
                    new
                    {
                        page = model.Page,
                        pageSize = model.PageSize
                    });
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                this.ToastError(
                    "الموعد المختار غير متاح أو الفترة مكتملة.");
            }
            else if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                this.ToastError(
                    "ليس لديك صلاحية لتعديل هذا الحجز.");
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                this.ToastError("الحجز غير موجود.");
            }
            else
            {
                this.ToastError(
                    "تعذر تعديل موعد الحجز، يرجى المحاولة مرة أخرى.");
            }
        }
        catch (HttpRequestException)
        {
            this.ToastError(
                "تعذر الاتصال بالخادم، يرجى المحاولة مرة أخرى.");
        }

        return RedirectToAction(
            nameof(Reschedule),
            new
            {
                id = model.AppointmentId,
                page = model.Page,
                pageSize = model.PageSize
            });
    }
}