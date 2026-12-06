using MediatR;

namespace TABIBK.Application.Features.DoctorRequests.CreateDoctorRequest;

public record CreateDoctorRequestCommand(
    string FullName,
    string PhoneNumber,
    string Email,
    int SpecializationId,
    string City,
    string ProfessionalTitle,
    int YearsOfExperience,
    string PersonalPhotoPath,
    string LicenseFilePath
) : IRequest<int>;
