using System;

namespace TABIBK.Application.Features.PatientClinics.GetAvailableSlots;

public class AvailableSlotDto
{
    public int? TimeSlotId { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int Capacity { get; set; }

    public int BookedCount { get; set; }

    public int RemainingCount =>
        Math.Max(0, Capacity - BookedCount);

    public bool IsAvailable => RemainingCount > 0;
}