namespace TABIBK.Models.Patient;

public class BookingContinueViewModel
{
    public int DoctorId { get; set; }

    public int ClinicId { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public string AccountOwnerName { get; set; } = string.Empty;

    public List<MyPatientViewModel> Patients { get; set; } = new();
}