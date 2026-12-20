using System.ComponentModel.DataAnnotations;

namespace TABIBK.Models.Admin;

public class DoctorRow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int BookingsCount { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PatientRow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string JoinedAt { get; set; } = string.Empty;
    public int BookingsCount { get; set; }
}


public class CreateSpecializationViewModel
{
    public string NameAr { get; set; } = string.Empty;

    public string NameEn { get; set; } = string.Empty;

    public IFormFile IconUrl { get; set; }
}
public class SpecializationViewModel
{
    public int Id { get; set; }

    public string NameAr { get; set; }

    public string NameEn { get; set; }

    public string? IconUrl { get; set; }

    public int DoctorsCount { get; set; }
}
public class SettingsViewModel
{
    [Required(ErrorMessage = "اسم المنصة مطلوب")]
    public string PlatformName { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الدعم مطلوب")]
    public string SupportPhone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
    public string? SupportEmail { get; set; }
}
