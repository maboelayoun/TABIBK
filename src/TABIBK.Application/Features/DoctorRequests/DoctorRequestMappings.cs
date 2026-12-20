using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Application.Features.DoctorRequests.Queries;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Features.DoctorRequests
{
    public static class DoctorRequestMappings
    {
        public static DoctorRequestDto ToDto(this DoctorRequest r) => new()
        {
            Id = r.Id,
            FullName = r.FullName,
            PhoneNumber = r.PhoneNumber,
            Email = r.Email,
            SpecializationId = r.SpecializationId,
            SpecializationName = r.Specialization?.NameAr,
            City = r.City,
            ProfessionalTitle = r.ProfessionalTitle,
            YearsOfExperience = r.YearsOfExperience,
            PersonalPhotoPath = r.PersonalPhotoPath,
            LicenseFilePath = r.LicenseFilePath,
            Status = r.Status.ToString(),
            CreatedAt = r.CreatedDate
        };
    }
}
