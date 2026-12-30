using MediatR;
using System;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.AddClinicWorkingPeriod;

public record AddClinicWorkingPeriodCommand : IRequest<int>
{
    public int ClinicId { get; init; }

    public DayOfWeek DayOfWeek { get; init; }

    public TimeOnly StartTime { get; init; }

    public TimeOnly EndTime { get; init; }
}