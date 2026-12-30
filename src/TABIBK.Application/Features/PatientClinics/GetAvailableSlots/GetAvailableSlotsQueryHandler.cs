using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.PatientClinics.GetAvailableSlots;

public class GetAvailableSlotsQueryHandler
    : IRequestHandler<GetAvailableSlotsQuery, AvailableSlotsResponse?>
{
    private readonly IClinicRepository _clinicRepository;

    public GetAvailableSlotsQueryHandler(
        IClinicRepository clinicRepository)
    {
        _clinicRepository = clinicRepository;
    }

    public async Task<AvailableSlotsResponse?> Handle(
        GetAvailableSlotsQuery request,
        CancellationToken cancellationToken)
    {
        return await _clinicRepository.GetAvailableSlotsAsync(
            request.ClinicId,
            request.Date,
            cancellationToken);
    }
}