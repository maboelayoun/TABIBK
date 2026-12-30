using MediatR;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.DeleteClinicWorkingPeriod;

public record DeleteClinicWorkingPeriodCommand : IRequest<bool>
{
    public int Id { get; init; }
}