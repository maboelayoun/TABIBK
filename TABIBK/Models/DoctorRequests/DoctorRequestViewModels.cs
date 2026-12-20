using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using TABIBK.Models.Admin;

namespace TABIBK.Models.DoctorRequests;

public class JoinDoctorViewModel
{
    [Required(ErrorMessage = "الاسم مطلوب")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
    public string Email { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "اختر التخصص")]
    public int SpecializationId { get; set; }

    [Required(ErrorMessage = "المدينة مطلوبة")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "المسمى المهني مطلوب")]
    public string ProfessionalTitle { get; set; } = string.Empty;

    [Range(0, 60, ErrorMessage = "سنوات الخبرة غير صحيحة")]
    public int YearsOfExperience { get; set; }

    [Required(ErrorMessage = "الصورة الشخصية مطلوبة")]
    public IFormFile? PersonalPhoto { get; set; }

    [Required(ErrorMessage = "ترخيص مزاولة المهنة مطلوب")]
    public IFormFile? LicenseFile { get; set; }

    // قائمة التخصصات للـ dropdown (بتتحمل من الـ API، مش من الفورم)
    [BindNever, ValidateNever]
    public List<SpecializationViewModel> Specializations { get; set; } = new();
}

//public class SpecializationViewModel
//{
//    public int Id { get; set; }

//    public string NameAr { get; set; } = string.Empty;
//}
public class VerifyDoctorOtpViewModel
{
    [Required] public string Email { get; set; } = string.Empty;
    [Required] public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز التحقق مطلوب")]
    [StringLength(8, MinimumLength = 4, ErrorMessage = "رمز التحقق غير صحيح")]
    public string Otp { get; set; } = string.Empty;
}
// ===== لشاشة الأدمن (لاحقاً) =====
public class DoctorRequestItem
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int SpecializationId { get; set; }
    public string? SpecializationName { get; set; }
    public string City { get; set; } = string.Empty;
    public string ProfessionalTitle { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string? PersonalPhotoPath { get; set; }
    public string? LicenseFilePath { get; set; }
    public string? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
}
