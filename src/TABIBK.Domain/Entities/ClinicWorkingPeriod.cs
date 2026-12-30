using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities;

public class ClinicWorkingPeriod : BaseEntity
{
    // Clinic Relationship
    public int ClinicId { get; set; }

    public Clinic Clinic { get; set; } = null!;

    // Working Day
    public DayOfWeek DayOfWeek { get; set; }

    // Working Hours
    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    // Status
    public bool IsActive { get; set; } = true;
}