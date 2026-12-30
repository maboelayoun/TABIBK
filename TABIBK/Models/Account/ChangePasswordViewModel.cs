using System.ComponentModel.DataAnnotations;

namespace TABIBK.Models.Account;

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "يرجى إدخال كلمة المرور الحالية.")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "يرجى إدخال كلمة المرور الجديدة.")]
    [MinLength(8, ErrorMessage = "كلمة المرور يجب ألا تقل عن 8 أحرف.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "يرجى تأكيد كلمة المرور الجديدة.")]
    [Compare(nameof(NewPassword),
        ErrorMessage = "تأكيد كلمة المرور غير مطابق.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}