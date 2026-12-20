using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net.Http.Headers;
using TABIBK.Extensions;
using TABIBK.Models.Admin;
using TABIBK.Models.Common;
using TABIBK.Models.DoctorPanel;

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
    public IActionResult Index()
    {
        var bookings = GetBookings();
        var model = new DoctorDashboardViewModel
        {
            DoctorName = User.Identity?.Name ?? "دكتور",
            TodayBookings = bookings.Count(b => b.Date == "10 ديسمبر 2026" && b.State == BookingState.Upcoming),
            ExaminedThisMonth = bookings.Count(b => b.State == BookingState.Examined),
            ClinicsCount = GetClinics().Count,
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
    public IActionResult Clinics() =>
        View(new DoctorClinicsViewModel { Clinics = GetClinics() });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddClinic(ClinicForm form)
    {
        if (!ModelState.IsValid)
            return View(nameof(Clinics), new DoctorClinicsViewModel { Clinics = GetClinics(), Form = form });

        // TODO: نادِ الـ API لإضافة العيادة
        TempData["Msg"] = $"تمت إضافة العيادة: {form.Name}";
        return RedirectToAction(nameof(Clinics));
    }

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
        Clinics = GetClinics(),
        Form = form
    };

    // ===== بيانات تجريبية (استبدلها بنداءات الـ API) =====
    private static List<ClinicRow> GetClinics() => new()
    {
        new() { Id = 1, Name = "عيادة الشفاء", City = "الفروانية", Address = "شارع الحبيب، مجمع الشفاء", Phone = "22000001", Hours = "09:00 - 17:00", Fee = 15 },
        new() { Id = 2, Name = "مركز النور الطبي", City = "حولي", Address = "شارع تونس، بناية 12", Phone = "22000002", Hours = "16:00 - 21:00", Fee = 20 },
    };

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
