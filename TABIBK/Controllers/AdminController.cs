using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TABIBK.Models.Admin;

namespace TABIBK.Controllers;

[Authorize]   // لاحقاً: [Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    // ===== لوحة التحكم =====
    public IActionResult Index()
    {
        var model = new AdminDashboardViewModel
        {
            AdminName = User.Identity?.Name ?? "المدير",
            PendingDoctorRequests = 12,
            ActiveDoctors = 45,
            RegisteredPatients = 520,
            TotalBookings = 1380,
            DoctorRequests = GetRequests(),
            LatestBookings = GetBookings().Take(3).ToList()
        };
        return View(model);
    }

    // ===== طلبات الأطباء =====
    public IActionResult DoctorRequests(int? id)
    {
        ViewBag.SelectedId = id;
        return View(GetRequests());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ApproveRequest(int id)
    {
        // TODO: نادِ الـ API لقبول الطلب
        TempData["Msg"] = "تم قبول طلب الانضمام";
        return RedirectToAction(nameof(DoctorRequests));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RejectRequest(int id)
    {
        // TODO: نادِ الـ API لرفض الطلب
        TempData["Msg"] = "تم رفض طلب الانضمام";
        return RedirectToAction(nameof(DoctorRequests));
    }

    // ===== الأطباء / المرضى / الحجوزات =====
    public IActionResult Doctors() => View(GetDoctors());
    public IActionResult Patients() => View(GetPatients());
    public IActionResult Bookings() => View(GetBookings());

    // ===== التخصصات =====
    public IActionResult Specialties() => View(GetSpecialties());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddSpecialty(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "اكتب اسم التخصص أولاً";
            return RedirectToAction(nameof(Specialties));
        }
        // TODO: نادِ الـ API لإضافة التخصص
        TempData["Msg"] = $"تمت إضافة التخصص: {name}";
        return RedirectToAction(nameof(Specialties));
    }

    // ===== الإعدادات =====
    [HttpGet]
    public IActionResult Settings() => View(new SettingsViewModel
    {
        PlatformName = "طبيبك",
        SupportPhone = "0000000000",
        SupportEmail = "support@tabibk.com"
    });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Settings(SettingsViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        // TODO: احفظ الإعدادات عبر الـ API
        TempData["Msg"] = "تم حفظ الإعدادات";
        return RedirectToAction(nameof(Settings));
    }

    // ===== بيانات تجريبية (استبدلها بنداءات الـ API) =====
    private static List<DoctorRequestRow> GetRequests() => new()
    {
        new() { Id = 1, DoctorName = "د. أحمد علي",  Specialty = "القلب والأوعية", RequestDate = "08 ديسمبر 2026" },
        new() { Id = 2, DoctorName = "د. سارة محمد", Specialty = "طب الأطفال",     RequestDate = "09 ديسمبر 2026" },
        new() { Id = 3, DoctorName = "د. عمر حسن",   Specialty = "طب الأسنان",     RequestDate = "09 ديسمبر 2026" },
        new() { Id = 4, DoctorName = "د. منى عادل",  Specialty = "الجلدية",        RequestDate = "10 ديسمبر 2026" },
    };

    private static List<BookingRow> GetBookings() => new()
    {
        new() { PatientName = "محمد إبراهيم", DoctorName = "د. خالد منصور", Date = "10 ديسمبر 2026 - 10:00 ص", Status = "Confirmed" },
        new() { PatientName = "هبة أحمد",     DoctorName = "د. سارة محمد",  Date = "10 ديسمبر 2026 - 02:30 م", Status = "Pending" },
        new() { PatientName = "علي محمود",    DoctorName = "د. عمر حسن",    Date = "09 ديسمبر 2026 - 06:00 م", Status = "Completed" },
        new() { PatientName = "نورا سمير",    DoctorName = "د. منى عادل",   Date = "08 ديسمبر 2026 - 12:00 م", Status = "Completed" },
    };

    private static List<DoctorRow> GetDoctors() => new()
    {
        new() { Id = 1, Name = "د. خالد منصور", Specialty = "العظام",         City = "الكويت",  Phone = "50000001", BookingsCount = 84, IsActive = true },
        new() { Id = 2, Name = "د. سارة محمد",  Specialty = "طب الأطفال",     City = "حولي",    Phone = "50000002", BookingsCount = 63, IsActive = true },
        new() { Id = 3, Name = "د. عمر حسن",    Specialty = "طب الأسنان",     City = "الفروانية", Phone = "50000003", BookingsCount = 41, IsActive = true },
        new() { Id = 4, Name = "د. منى عادل",   Specialty = "الجلدية",        City = "الجهراء", Phone = "50000004", BookingsCount = 12, IsActive = false },
    };

    private static List<PatientRow> GetPatients() => new()
    {
        new() { Id = 1, Name = "محمد إبراهيم", Phone = "60000001", Email = "m.ibrahim@mail.com", JoinedAt = "01 ديسمبر 2026", BookingsCount = 5 },
        new() { Id = 2, Name = "هبة أحمد",     Phone = "60000002", Email = null,                  JoinedAt = "03 ديسمبر 2026", BookingsCount = 2 },
        new() { Id = 3, Name = "علي محمود",    Phone = "60000003", Email = "ali.m@mail.com",     JoinedAt = "05 ديسمبر 2026", BookingsCount = 1 },
    };

    private static List<SpecialtyRow> GetSpecialties() => new()
    {
        new() { Id = 1, Name = "القلب والأوعية", DoctorsCount = 8 },
        new() { Id = 2, Name = "طب الأطفال",     DoctorsCount = 12 },
        new() { Id = 3, Name = "طب الأسنان",     DoctorsCount = 10 },
        new() { Id = 4, Name = "الجلدية",        DoctorsCount = 6 },
        new() { Id = 5, Name = "العظام",         DoctorsCount = 9 },
    };
}
