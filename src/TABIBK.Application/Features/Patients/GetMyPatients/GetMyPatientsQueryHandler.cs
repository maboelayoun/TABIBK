using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Patients.GetMyPatients;

public class GetMyPatientsQueryHandler
    : IRequestHandler<GetMyPatientsQuery, List<MyPatientDto>>
{
    private readonly IPatientRepository _repository;

    public GetMyPatientsQueryHandler(
        IPatientRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<MyPatientDto>> Handle(
        GetMyPatientsQuery request,
        CancellationToken cancellationToken)
    {
        var patients = await _repository.GetByUserIdAsync(
            request.UserId,
            cancellationToken);

        return patients.Select(p => new MyPatientDto
        {
            Id = p.Id,
            FullName = p.FullName,
            MobileNumber = p.MobileNumber,
            DateOfBirth = p.DateOfBirth,
            Gender = p.Gender,
            IsAccountOwner = p.IsAccountOwner
        }).ToList();
    }
}