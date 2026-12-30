using System;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Bookings.Queries.GetBookingReceipt;

public class BookingReceiptDto
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public int ClinicId { get; set; }

    public string ClinicName { get; set; } = string.Empty;

    public string ClinicAddress { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int QueueNumber { get; set; }

    public TimeOnly ExpectedStartTime { get; set; }

    public TimeOnly ExpectedEndTime { get; set; }

    public AppointmentStatus Status { get; set; }
    public int PatientsPerHour { get; set; }
    public string? DoctorImageUrl { get; set; }

    public string SpecializationName { get; set; } = string.Empty;

    public string GovernorateName { get; set; } = string.Empty;

    public string? DistrictName { get; set; }

    public string? VillageName { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }
}