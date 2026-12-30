using System;

namespace TABIBK.API.Models.Requests.Bookings;

public class RescheduleBookingRequest
{
    public DateOnly NewDate { get; set; }

    public TimeOnly NewStartTime { get; set; }

    public TimeOnly NewEndTime { get; set; }
}