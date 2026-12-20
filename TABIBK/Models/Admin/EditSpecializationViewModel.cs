using System.ComponentModel.DataAnnotations;

namespace TABIBK.Models.Admin
{
    public class EditSpecializationViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم بالعربية مطلوب")]
        public string NameAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "الاسم بالإنجليزية مطلوب")]
        public string NameEn { get; set; } = string.Empty;

        // اختيارية: لو فاضية تفضل الأيقونة القديمة
        public IFormFile? Icon { get; set; }
    }
}
