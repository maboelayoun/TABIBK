using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.PatientClinics.GetClinicDetails;

public class GetPatientClinicDetailsQueryHandler
    : IRequestHandler<
        GetPatientClinicDetailsQuery,
        PatientClinicDetailsDto?>
{
    private readonly IClinicRepository _repository;

    public GetPatientClinicDetailsQueryHandler(
        IClinicRepository repository)
    {
        _repository = repository;
    }

    public async Task<PatientClinicDetailsDto?> Handle(
        GetPatientClinicDetailsQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetPublicDetailsAsync(
            request.ClinicId,
            cancellationToken);
    }
}