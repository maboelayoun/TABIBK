using System;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Bookings.Queries.GetBookings;

public class BookingListItemDto
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public int ClinicId { get; set; }

    public string ClinicName { get; set; } = string.Empty;

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int QueueNumber { get; set; }

    public AppointmentStatus Status { get; set; }
}