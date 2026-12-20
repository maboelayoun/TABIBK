using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.DoctorRequests.Queries
{
    public class DoctorRequestDto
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
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
