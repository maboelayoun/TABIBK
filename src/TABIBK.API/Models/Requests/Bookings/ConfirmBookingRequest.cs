using System;

namespace TABIBK.API.Models.Requests.Bookings;

public class ConfirmBookingRequest
{
    public int DoctorId { get; set; }

    public int ClinicId { get; set; }

    public int? PatientId { get; set; }

    public bool BookForSelf { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }
}