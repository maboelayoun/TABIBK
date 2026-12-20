using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.DoctorRequests.Queries;
using TABIBK.Application.Interfaces;

public class GetPendingDoctorRequestsQueryHandler
    : IRequestHandler<GetPendingDoctorRequestsQuery, List<DoctorRequestDto>>
{
    private readonly IDoctorRequestRepository _repository;

    public GetPendingDoctorRequestsQueryHandler(IDoctorRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<DoctorRequestDto>> Handle(
        GetPendingDoctorRequestsQuery request,
        CancellationToken cancellationToken)
    {
        var requests = await _repository.GetPendingAsync();

        return requests.Select(r => new DoctorRequestDto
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
        }).ToList();
    }
}