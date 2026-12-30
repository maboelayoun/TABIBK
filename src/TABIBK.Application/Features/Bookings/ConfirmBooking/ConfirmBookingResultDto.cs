using System;

namespace TABIBK.Application.Features.Bookings.ConfirmBooking;

public class ConfirmBookingResultDto
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int ClinicId { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int QueueNumber { get; set; }

    public TimeOnly ExpectedStartTime { get; set; }

    public TimeOnly ExpectedEndTime { get; set; }
}