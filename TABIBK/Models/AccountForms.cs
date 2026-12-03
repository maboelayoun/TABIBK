using System.ComponentModel.DataAnnotations;
using TABIBK.Domain.Enums;

namespace TABIBK.Models;

public class PhoneAccountInput
{
    [Required(ErrorMessage = "أدخل رقم الهاتف.")]
    [StringLength(40, ErrorMessage = "أدخل رقم هاتف محمول صحيحاً.")]
    public string? PhoneNumber { get; set; }
}

public sealed class RegisterAccountInput : PhoneAccountInput
{
    [Required(ErrorMessage = "أدخل اسمك بالكامل.")]
    [StringLength(100, ErrorMessage = "الاسم يجب ألا يتجاوز ١٠٠ حرف.")]
    public string? FullName { get; set; }

    [Required(ErrorMessage = "أدخل بريدك الإلكتروني.")]
    [EmailAddress(ErrorMessage = "أدخل بريداً إلكترونياً صحيحاً.")]
    [StringLength(254, ErrorMessage = "البريد الإلكتروني طويل جداً.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "أدخل كلمة المرور.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "استخدم من ٨ إلى ١٢٨ حرفاً.")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "أعد كتابة كلمة المرور.")]
    [Compare(nameof(Password), ErrorMessage = "كلمتا المرور غير متطابقتين.")]
    public string? ConfirmPassword { get; set; }

    public bool AcceptTerms { get; set; }
}

public sealed class LoginAccountInput : PhoneAccountInput
{
    [Required(ErrorMessage = "أدخل كلمة المرور.")]
    [StringLength(128, ErrorMessage = "كلمة المرور طويلة جداً.")]
    public string? Password { get; set; }

    public bool RememberMe { get; set; }
}

public sealed record AccountPhoneField(string Placeholder, string? Value);
public sealed class EmailAccountInput
{
    [Required(ErrorMessage = "أدخل بريدك الإلكتروني.")]
    [EmailAddress(ErrorMessage = "أدخل بريداً إلكترونياً صحيحاً.")]
    [StringLength(254, ErrorMessage = "البريد الإلكتروني طويل جداً.")]
    public string? Email { get; set; }
}

public sealed record AccountEmailField(string? Value);
public sealed record AccountEmailAction(string Action, string? Email, string Description, string BackUrl, string BackText);
public sealed record VerifyAccountViewModel(string MaskedEmail, OtpPurpose Purpose, DateTime ResendAt)
{
    public bool IsLogin => Purpose == OtpPurpose.EmailLogin;
    public bool IsEnrollment => Purpose == OtpPurpose.EmailEnrollment;
}
