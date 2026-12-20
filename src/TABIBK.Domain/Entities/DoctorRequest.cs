using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;
using TABIBK.Domain.Enums;

namespace TABIBK.Domain.Entities
{
    public class DoctorRequest:BaseEntity
    {
        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }
        //public int role { get; set; }

        public int SpecializationId { get; set; }

        public string City { get; set; } = string.Empty;
        public string ProfessionalTitle { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; } 

        public string PersonalPhotoPath { get; set; } = string.Empty;

        public string LicenseFilePath { get; set; } = string.Empty;
        public string? OtpCode { get; set; }
        public DateTime? OtpExpiry { get; set; }
        public bool IsEmailVerified { get; set; }

        public DoctorRequestStatus Status { get; set; }
        public Specialization Specialization { get; set; } = null!;
    }
}
