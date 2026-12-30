using System.ComponentModel.DataAnnotations;

namespace TABIBK.Models.Patient;

public class PatientProfileViewModel
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "يرجى إدخال الاسم.")]
    [StringLength(150, MinimumLength = 3,
        ErrorMessage = "الاسم يجب أن يكون بين 3 و150 حرفًا.")]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح.")]
    public string? Email { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }
}