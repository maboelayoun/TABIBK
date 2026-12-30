namespace TABIBK.Models.Patient;

public class BookingReviewViewModel
{
    public int DoctorId { get; set; }

    public int ClinicId { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public string PatientSelection { get; set; } = string.Empty;

    public int? PatientId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public string DoctorName { get; set; } = string.Empty;

    public string ClinicName { get; set; } = string.Empty;

    public string ClinicAddress { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }
}