using MediatR;
using Microsoft.AspNetCore.Http;

namespace TABIBK.Application.Features.DoctorRequests.CreateDoctorRequest;

public record CreateDoctorRequestCommand(
    string FullName,
    string PhoneNumber,
    string Email,
    int SpecializationId,
    string City,
    string ProfessionalTitle,
    int YearsOfExperience,
    IFormFile PersonalPhotoPath,
    IFormFile LicenseFilePath
) : IRequest<int>;
