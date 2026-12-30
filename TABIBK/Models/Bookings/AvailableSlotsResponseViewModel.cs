namespace TABIBK.Models.Bookings;

public class AvailableSlotsResponseViewModel
{
    public DateOnly Date { get; set; }

    public List<AvailableSlotViewModel> Slots { get; set; } = new();
}

public class AvailableSlotViewModel
{
    public int? TimeSlotId { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int Capacity { get; set; }

    public int BookedCount { get; set; }

    public int RemainingCount { get; set; }

    public bool IsAvailable { get; set; }
}