using MediatR;
using System;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.UpdateClinicWorkingPeriod;

public record UpdateClinicWorkingPeriodCommand : IRequest<bool>
{
    public int Id { get; init; }

    public int ClinicId { get; init; }

    public DayOfWeek DayOfWeek { get; init; }

    public TimeOnly StartTime { get; init; }

    public TimeOnly EndTime { get; init; }

    public bool IsActive { get; init; }
}