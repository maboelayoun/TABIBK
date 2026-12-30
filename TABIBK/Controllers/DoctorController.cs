using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using TABIBK.Extensions;
using TABIBK.Models.Admin;
using TABIBK.Models.Common;
using TABIBK.Models.DoctorPanel;
using TABIBK.Models.Locations;

namespace TABIBK.Controllers;

[Authorize]   // لاحقاً: [Authorize(Roles = "Doctor")]
public class DoctorController : Controller
{
    private readonly HttpClient _httpClient;

    public DoctorController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("Api");
    }

    // عدد الإشعارات غير المقروءة يظهر على القائمة الجانبية في كل الصفحات
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        ViewData["UnreadCount"] = GetNotifications().Count(n => !n.IsRead);
        base.OnActionExecuting(context);
    }

    // ===== لوحة التحكم =====
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> Index()
    {
        var bookings = GetBookings();
        var clincs =await  GetClinics();
        var ClinicsCount = clincs.Count(x=>x.IsActive);
        var model = new DoctorDashboardViewModel
        {
          
            DoctorName = User.Identity?.Name ?? "دكتور",
            TodayBookings = bookings.Count(b => b.Date == "10 ديسمبر 2026" && b.State == BookingState.Upcoming),
            ExaminedThisMonth = bookings.Count(b => b.State == BookingState.Examined),
            ClinicsCount = ClinicsCount,
            UnreadNotifications = GetNotifications().Count(n => !n.IsRead),
            Today = bookings.Where(b => b.Date == "10 ديسمبر 2026").ToList(),
            Notifications = GetNotifications().Take(4).ToList()
        };
        return View(model);
    }

    // ===== الحجوزات =====
    public IActionResult Bookings() => View(BuildBookingsModel(new AddBookingForm()));

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddBooking(AddBookingForm form)
    {
        if (!ModelState.IsValid)
            return View(nameof(Bookings), BuildBookingsModel(form));

        // TODO: نادِ الـ API: سجّل المريض (لو جديد) وأنشئ الحجز بمصدر = Clinic
        TempData["Msg"] = $"تم تسجيل حجز المريض {form.PatientName}";
        return RedirectToAction(nameof(Bookings));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult MarkExamined(int id)
    {
        // TODO: نادِ الـ API: غيّر حالة الحجز إلى Examined
        TempData["Msg"] = "تم تسجيل الكشف";
        return RedirectToAction(nameof(Bookings));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CancelBooking(int id)
    {
        // TODO: نادِ الـ API: غيّر حالة الحجز إلى Cancelled
        TempData["Msg"] = "تم إلغاء الحجز";
        return RedirectToAction(nameof(Bookings));
    }

    // ===== العيادات =====
    #region Clincs

     [Authorize(Roles = "Doctor")]
    public async Task< IActionResult> Clinics() =>
        View(new DoctorClinicsViewModel { Clinics =await GetClinics() });
    [Authorize(Roles = "Doctor")]
    public async Task<List<ClinicItemViewModel>> GetClinics()
    {
        List<ClinicItemViewModel> clincs = new List<ClinicItemViewModel>();
        //List<ClinicItemViewModel> clinics = new()
        //{
        //    new() { Id = 1, Name = "عيادة الشفاء", City = "الفروانية", Address = "شارع الحبيب، مجمع الشفاء", PhoneNumber = "22000001", ConsultationFee = 15 },
        //    new() { Id = 2, Name = "مركز النور الطبي", City = "حولي", Address = "شارع تونس، بناية 12", PhoneNumber = "22000002", ConsultationFee = 20 },
        //};

        var token = await HttpContext.GetTokenAsync("access_token");

        if (string.IsNullOrEmpty(token))
            return clincs;

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/clinics/my");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            return clincs;

        var clinics = await response.Content
            .ReadFromJsonAsync<List<ClinicItemViewModel>>();



        return clinics ?? new List<ClinicItemViewModel>();
    }
    [HttpPost]
    [Authorize(Roles = "Doctor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddClinic(
    DoctorClinicsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "تأكد من البيانات المدخلة";
             this.ToastError("تأكد من البيانات المدخلة");
            return RedirectToAction(nameof(Clinics));
        }


        var token = await HttpContext.GetTokenAsync("access_token");

        var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "api/clinics"
                    );

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                token
            );

        request.Content = JsonContent.Create(model.Form);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "تعذر إضافة العيادة";
            this.ToastError("تعذر إضافة العيادة");
            return RedirectToAction(nameof(Clinics));
        }

        TempData["Success"] = "تمت إضافة العيادة بنجاح";
        this.ToastSuccess("تمت إضافة العيادة بنجاح");

        return RedirectToAction(nameof(Clinics));
    }
   // ---------- مساعد: نداء الـ API مع الـ token ----------
private async Task<HttpResponseMessage> ApiAsync(HttpMethod method, string url, HttpContent? content = null)
    {
        using var request = new HttpRequestMessage(method, url) { Content = content };

        var token = await HttpContext.GetTokenAsync("access_token");
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await _httpClient.SendAsync(request);
    }

    // ---------- 1) الـ JS بينادي ده علشان يملا النافذة: GET api/Clinics/{id} ----------
    [HttpGet]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> ClinicDetails(int id)
    {
        try
        {
            var response = await ApiAsync(HttpMethod.Get, $"api/Clinics/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
            if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode);

            var clinic = await response.Content.ReadFromJsonAsync<EditClinicViewModel>();
            return clinic is null ? NotFound() : Json(clinic);      // JSON بـ camelCase (id, name, isActive...)
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"ClinicDetails exception: {ex.Message}");
            return StatusCode(502);
        }
    }

    // ---------- 2) حفظ التعديل: PUT api/Clinics/{id} ----------
    [HttpPost]
    //[ValidateAntiForgeryToken]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> EditClinic(EditClinicViewModel model)
    {
        if (!ModelState.IsValid)
        {
            this.ToastError("تأكد من صحة بيانات العيادة");
            return RedirectToAction(nameof(Clinics));
        }

        try
        {
            // ⚠️ طابق الـ URL وأسماء الحقول مع الـ Swagger
            var response = await ApiAsync(HttpMethod.Put, $"api/Clinics/{model.Id}", JsonContent.Create(model));

            if (response.IsSuccessStatusCode)
            {
                this.ToastUpdated(model.IsActive
                    ? "تم تعديل بيانات العيادة بنجاح"
                    : "تم حفظ التعديلات وإيقاف العيادة");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"EditClinic failed: {(int)response.StatusCode} {error}");

                this.ToastError(response.StatusCode == HttpStatusCode.Forbidden
                    ? "لا تملك صلاحية تعديل هذه العيادة"
                    : $"تعذر تعديل العيادة ({(int)response.StatusCode})");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"EditClinic exception: {ex.Message}");
            this.ToastError("تعذر الاتصال بالسيرفر");
        }

        return RedirectToAction(nameof(Clinics));
    }
    [HttpPost]
    //[ValidateAntiForgeryToken]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> Delete(int id)
    {
        var token = await HttpContext.GetTokenAsync(
            "access_token");

        if (string.IsNullOrEmpty(token))
            return Unauthorized();

        using var request = new HttpRequestMessage(
            HttpMethod.Delete,
            $"api/clinics/{id}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "فشل حذف العيادة";
            this.ToastError("فشل حذف العيادة");

            return RedirectToAction(nameof(Clinics));
        }

        TempData["Success"] = "تم حذف العيادة بنجاح";
        this.ToastSuccess("تم حذف العيادة بنجاح");

        return RedirectToAction(nameof(Clinics));
    }
    // ======================================================================
    //  DoctorController: صفحة إضافة مواعيد العيادة
    //  الـ API عندك: POST api/Clinics/{clinicId}/working-periods   (فترة واحدة في الطلب)
    //      body: { clinicId, dayOfWeek, startTime, endTime }
    //  يحتاج:  using System.Net;
    //          using TABIBK.Extensions;
    //          using TABIBK.Models.DoctorPanel;
    //  ويعتمد على دالة ApiAsync الموجودة في DoctorClinicEditActions.cs
    //  وعلى EditClinicViewModel (بنجيب منه اسم العيادة والمرضى في الساعة)
    // ======================================================================

    // ===== عرض الصفحة (الزرار "إدارة المواعيد" بيودّي هنا) =====
    [HttpGet]
    public async Task<IActionResult> ClinicSchedule(int id)
    {
        try
        {
            // 1) بيانات العيادة: GET api/Clinics/{id}
            var clinicResponse = await ApiAsync(HttpMethod.Get, $"api/Clinics/{id}");

            if (clinicResponse.StatusCode == HttpStatusCode.NotFound)
            {
                this.ToastWarning("العيادة غير موجودة");
                return RedirectToAction(nameof(Clinics));
            }
            if (!clinicResponse.IsSuccessStatusCode)
            {
                var error = await clinicResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"ClinicSchedule failed: {(int)clinicResponse.StatusCode} {error}");
                this.ToastError($"تعذر تحميل العيادة ({(int)clinicResponse.StatusCode})");
                return RedirectToAction(nameof(Clinics));
            }

            var clinic = await clinicResponse.Content.ReadFromJsonAsync<EditClinicViewModel>();
            if (clinic is null) return RedirectToAction(nameof(Clinics));

            var model = new ClinicScheduleViewModel
            {
                ClinicId = clinic.Id,
                ClinicName = clinic.Name,
                PatientsPerHour = clinic.PatientsPerHour
            };

            // 2) الفترات المضافة (اختياري). ⚠️ عدّل الـ URL حسب الـ endpoint عندك.
            //    لو مش موجود لسه، الصفحة بتشتغل عادي وبتعرض "لا توجد فترات".
            try
            {
                var periodsResponse = await ApiAsync(HttpMethod.Get, $"api/Clinics/{id}/working-periods");
                if (periodsResponse.IsSuccessStatusCode)
                    model.Periods = await periodsResponse.Content.ReadFromJsonAsync<List<WorkingPeriodItem>>() ?? new();
            }
            catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException)
            {
                Console.WriteLine($"ClinicSchedule periods skipped: {ex.Message}");
            }

            return View(model);
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"ClinicSchedule exception: {ex.Message}");
            this.ToastError("تعذر الاتصال بالسيرفر");
            return RedirectToAction(nameof(Clinics));
        }
    }
    // ===== إلموقع =====
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetGovernorates()
    {
        var response = await _httpClient.GetAsync(
            "api/Locations/governorates");

        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode);

        var data = await response.Content.ReadFromJsonAsync<
            List<LocationDto>>();

        return Json(data);
    }
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetCenters(int governorateId)
    {
        if (governorateId <= 0)
            return BadRequest();

        var response = await _httpClient.GetAsync(
            $"api/Locations/centers/{governorateId}");

        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode);

        var data = await response.Content.ReadFromJsonAsync<
            List<LocationDto>>();

        return Json(data);
    }
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetVillages(int centerId)
    {
        if (centerId <= 0)
            return BadRequest();

        var response = await _httpClient.GetAsync(
            $"api/Locations/villages/{centerId}");

        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode);

        var data = await response.Content.ReadFromJsonAsync<
            List<LocationDto>>();

        return Json(data);
    }
    // ===== إضافة فترة لواحد أو أكتر من الأيام =====
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddWorkingPeriods(AddWorkingPeriodForm form)
    {
        var back = RedirectToAction(nameof(ClinicSchedule), new { id = form.ClinicId });

        // فحص أولي على السيرفر (الـ API بيفحص الملكية والتداخل تاني)
        var days = form.Days.Where(d => d is >= 0 and <= 6).Distinct().OrderBy(d => d).ToList();
        if (days.Count == 0)
        {
            this.ToastError("اختر يوماً واحداً على الأقل");
            return back;
        }

        if (!TimeSpan.TryParse(form.StartTime, out var start) ||
            !TimeSpan.TryParse(form.EndTime, out var end) ||
            end <= start)
        {
            this.ToastError("وقت النهاية يجب أن يكون بعد وقت البداية");
            return back;
        }

        string[] dayNames = { "الأحد", "الاثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت" };   // DayOfWeek: الأحد = 0
        var added = 0;
        var failed = new List<string>();

        foreach (var day in days)
        {
            try
            {
                var body = new
                {
                    clinicId = form.ClinicId,
                    dayOfWeek = day,
                    startTime = start.ToString(@"hh\:mm\:ss"),     // "09:00:00"
                    endTime = end.ToString(@"hh\:mm\:ss")
                };

                var response = await ApiAsync(HttpMethod.Post,
                    $"api/Clinics/{form.ClinicId}/working-periods", JsonContent.Create(body));

                if (response.IsSuccessStatusCode)
                {
                    added++;
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"AddWorkingPeriods ({dayNames[day]}) failed: {(int)response.StatusCode} {error}");
                    failed.Add(dayNames[day]);
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"AddWorkingPeriods exception: {ex.Message}");
                failed.Add(dayNames[day]);
            }
        }

        if (failed.Count == 0)
            this.ToastAdded(added == 1 ? "تمت إضافة فترة العمل بنجاح" : $"تمت إضافة فترة العمل لـ {added} أيام بنجاح");
        else if (added > 0)
            this.ToastWarning($"تمت الإضافة لـ {added} أيام، وتعذر في: {string.Join("، ", failed)} (غالباً تتداخل مع فترة موجودة)");
        else
            this.ToastError($"تعذر إضافة الفترة في: {string.Join("، ", failed)} (غالباً تتداخل مع فترة موجودة)");

        return back;
    }
    #endregion
    // ===== الإشعارات =====
    public IActionResult Notifications() => View(GetNotifications());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult MarkAllRead()
    {
        // TODO: نادِ الـ API لتعليم الإشعارات كمقروءة
        TempData["Msg"] = "تم تعليم كل الإشعارات كمقروءة";
        return RedirectToAction(nameof(Notifications));
    }

    // ===== التقارير =====
    public IActionResult Reports() => View(new DoctorReportViewModel
    {
        Months = new()
        {
            new() { Label = "يوليو",    Website = 18, Clinic = 9 },
            new() { Label = "أغسطس",   Website = 22, Clinic = 12 },
            new() { Label = "سبتمبر",  Website = 25, Clinic = 10 },
            new() { Label = "أكتوبر",  Website = 30, Clinic = 14 },
            new() { Label = "نوفمبر",  Website = 34, Clinic = 11 },
            new() { Label = "ديسمبر",  Website = 20, Clinic = 8 },
        }
    });

    // ===== الملف الشخصي =====
    [HttpGet]
    public IActionResult Profile() => View(new DoctorProfileForm
    {
        FullName = User.Identity?.Name ?? "د. خالد منصور",
        Specialty = "العظام",
        PhoneNumber = "50000001",
        Email = "doctor@tabibk.com",
        YearsOfExperience = 12,
        Bio = "استشاري جراحة العظام والمفاصل."
    });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Profile(DoctorProfileForm form)
    {
        if (!ModelState.IsValid) return View(form);

        // TODO: احفظ البيانات عبر الـ API، وارفع form.Photo لو موجودة
        TempData["Msg"] = "تم حفظ بياناتك الشخصية";
        return RedirectToAction(nameof(Profile));
    }

    // ===== مساعدات =====
    private DoctorBookingsViewModel BuildBookingsModel(AddBookingForm form) => new()
    {
        Items = GetBookings(),
        //Clinics = GetClinics(),
        Form = form
    };

    // ===== بيانات تجريبية (استبدلها بنداءات الـ API) =====
    //private static List<ClinicRow> GetClinics() => new()
    //{
    //    new() { Id = 1, Name = "عيادة الشفاء", City = "الفروانية", Address = "شارع الحبيب، مجمع الشفاء", Phone = "22000001", Hours = "09:00 - 17:00", Fee = 15 },
    //    new() { Id = 2, Name = "مركز النور الطبي", City = "حولي", Address = "شارع تونس، بناية 12", Phone = "22000002", Hours = "16:00 - 21:00", Fee = 20 },
    //};
  

    private static List<DoctorBookingRow> GetBookings() => new()
    {
        new() { Id = 1, PatientName = "محمد إبراهيم", Phone = "60000001", ClinicName = "عيادة الشفاء",   Date = "10 ديسمبر 2026", Time = "10:00 ص", Source = BookingSource.Website, State = BookingState.Upcoming },
        new() { Id = 2, PatientName = "هبة أحمد",     Phone = "60000002", ClinicName = "عيادة الشفاء",   Date = "10 ديسمبر 2026", Time = "11:30 ص", Source = BookingSource.Clinic,  State = BookingState.Upcoming },
        new() { Id = 3, PatientName = "علي محمود",    Phone = "60000003", ClinicName = "مركز النور الطبي", Date = "10 ديسمبر 2026", Time = "05:00 م", Source = BookingSource.Website, State = BookingState.Upcoming },
        new() { Id = 4, PatientName = "نورا سمير",    Phone = "60000004", ClinicName = "عيادة الشفاء",   Date = "09 ديسمبر 2026", Time = "12:00 م", Source = BookingSource.Website, State = BookingState.Examined },
        new() { Id = 5, PatientName = "ياسر حسن",     Phone = "60000005", ClinicName = "مركز النور الطبي", Date = "08 ديسمبر 2026", Time = "06:00 م", Source = BookingSource.Clinic,  State = BookingState.Examined },
        new() { Id = 6, PatientName = "منى فؤاد",     Phone = "60000006", ClinicName = "عيادة الشفاء",   Date = "07 ديسمبر 2026", Time = "09:30 ص", Source = BookingSource.Website, State = BookingState.Cancelled },
    };

    private static List<DoctorNotificationRow> GetNotifications() => new()
    {
        new() { Id = 1, Message = "حجز جديد من محمد إبراهيم يوم 10 ديسمبر الساعة 10:00 ص", TimeAgo = "منذ 5 دقائق",  IsRead = false },
        new() { Id = 2, Message = "حجز جديد من علي محمود يوم 10 ديسمبر الساعة 05:00 م",     TimeAgo = "منذ ساعة",     IsRead = false },
        new() { Id = 3, Message = "ألغت منى فؤاد حجزها يوم 07 ديسمبر",                      TimeAgo = "منذ 3 أيام",   IsRead = true },
        new() { Id = 4, Message = "حجز جديد من نورا سمير يوم 09 ديسمبر الساعة 12:00 م",      TimeAgo = "منذ 4 أيام",   IsRead = true },
    };




}
