namespace TABIBK.Models.Admin
{
    // شكل الطبيب اللي بيرجع من GET api/Doctors (طابقه مع DoctorDto في الـ API)
    public class DoctorListItem
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string SpecializationName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
    }
}
