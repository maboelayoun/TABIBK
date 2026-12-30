using System.ComponentModel.DataAnnotations;

namespace TABIBK.Models.DoctorPanel;

// ===== مصدر الحجز =====
// Website = المريض حجز من الموقع
// Clinic  = المريض زار العيادة وسجّله الدكتور بنفسه
public static class BookingSource
{
    public const string Website = "Website";
    public const string Clinic = "Clinic";
}

// ===== حالة الحجز =====
// Upcoming = قادم | Examined = تم الكشف | Cancelled = ملغي
public static class BookingState
{
    public const string Upcoming = "Upcoming";
    public const string Examined = "Examined";
    public const string Cancelled = "Cancelled";
}

public class DoctorBookingRow
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string Source { get; set; } = BookingSource.Website;
    public string State { get; set; } = BookingState.Upcoming;
}

public class DoctorNotificationRow
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public string TimeAgo { get; set; } = string.Empty;
    public bool IsRead { get; set; }
}

public class ClinicRow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Hours { get; set; } = string.Empty;
    public decimal Fee { get; set; }
}

public class ClinicForm
{
    [Required(ErrorMessage = "اسم العيادة مطلوب")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "المدينة مطلوبة")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "العنوان مطلوب")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم هاتف العيادة مطلوب")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "وقت الفتح مطلوب")]
    public string OpensAt { get; set; } = "09:00";

    [Required(ErrorMessage = "وقت الإغلاق مطلوب")]
    public string ClosesAt { get; set; } = "17:00";

    [Range(0, 100000, ErrorMessage = "سعر الكشف غير صحيح")]
    public decimal Fee { get; set; }
}

public class AddBookingForm
{
    [Required(ErrorMessage = "اسم المريض مطلوب")]
    public string PatientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "اختر العيادة")]
    public int ClinicId { get; set; }

    [Required(ErrorMessage = "التاريخ مطلوب")]
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "الوقت مطلوب")]
    public string Time { get; set; } = string.Empty;
}

public class DoctorProfileForm
{
    [Required(ErrorMessage = "الاسم مطلوب")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "التخصص مطلوب")]
    public string Specialty { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
    public string? Email { get; set; }

    [Range(0, 60, ErrorMessage = "سنوات الخبرة غير صحيحة")]
    public int YearsOfExperience { get; set; }

    [MaxLength(600, ErrorMessage = "النبذة طويلة (الحد 600 حرف)")]
    public string? Bio { get; set; }

    public IFormFile? Photo { get; set; }
}

// ===== نماذج الصفحات =====
public class DoctorDashboardViewModel
{
    public string DoctorName { get; set; } = string.Empty;
    public int TodayBookings { get; set; }
    public int ExaminedThisMonth { get; set; }
    public int ClinicsCount { get; set; }
    public int UnreadNotifications { get; set; }
    public List<DoctorBookingRow> Today { get; set; } = new();
    public List<DoctorNotificationRow> Notifications { get; set; } = new();
}

public class DoctorBookingsViewModel
{
    public List<DoctorBookingRow> Items { get; set; } = new();
    public List<ClinicRow> Clinics { get; set; } = new();
    public AddBookingForm Form { get; set; } = new();
}

//public class DoctorClinicsViewModel
//{
//    public List<ClinicRow> Clinics { get; set; } = new();
//    public ClinicForm Form { get; set; } = new();
//}


public class DoctorClinicsViewModel
{
    public List<ClinicItemViewModel> Clinics { get; set; } = new();

    public CreateClinicViewModel Form { get; set; } = new();
}

public class CreateClinicViewModel
{
    [Required(ErrorMessage = "اسم العيادة مطلوب")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "المحافظة مطلوبة")]
    [Range(1, int.MaxValue, ErrorMessage = "اختر المحافظة")]
    public int GovernorateId { get; set; }

    public int? CenterId { get; set; }

    public int? VillageId { get; set; }

    [Required(ErrorMessage = "العنوان مطلوب")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Range(0, 100000, ErrorMessage = "سعر الكشف غير صحيح")]
    public decimal ConsultationFee { get; set; }

    [Range(1, 6, ErrorMessage = "عدد المرضى يجب أن يكون من 1 إلى 6")]
    public int PatientsPerHour { get; set; } = 4;

    [Range(-90, 90)]
    public decimal? Latitude { get; set; }

    [Range(-180, 180)]
    public decimal? Longitude { get; set; }
}
public class EditClinicViewModel : CreateClinicViewModel
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
}

public class ClinicItemViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    //public string Governorate { get; set; } = string.Empty;

    // public string City { get; set; } = string.Empty;
    // Governorate (Required)
    public int GovernorateId { get; set; }


    // Center (Optional)
    public int? CenterId { get; set; }


    // Village (Optional)
    public int? VillageId { get; set; }

    public string Address { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public int PatientsPerHour { get; set; }

    public bool IsActive { get; set; }
}
public class MonthStat
{
    public string Label { get; set; } = string.Empty;
    public int Website { get; set; }
    public int Clinic { get; set; }
    public int Total => Website + Clinic;
}

public class DoctorReportViewModel
{
    public List<MonthStat> Months { get; set; } = new();
    public int TotalExamined => Months.Sum(m => m.Total);
    public int FromWebsite => Months.Sum(m => m.Website);
    public int FromClinic => Months.Sum(m => m.Clinic);
}
