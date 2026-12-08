using System.ComponentModel.DataAnnotations;

namespace TABIBK.Models.ViewModels
{
    public class VerifyOtpViewModel
    {
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "الكود مطلوب")]
        public string Code { get; set; } = string.Empty;
    }
}
