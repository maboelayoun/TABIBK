using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TABIBK.Application.Features.Doctors
{
    public class DoctorDto
    {
        public int Id { get; set; }                    // Doctor.Id (مش User.Id)
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public decimal? ConsultationFee { get; set; }
        public string? Email { get; set; }
        public string? SpecializationName { get; set; }
        public string? City { get; set; }

        public bool IsActive { get; set; }             // من User.IsActive
        public bool IsVerified { get; set; }
    }
}
