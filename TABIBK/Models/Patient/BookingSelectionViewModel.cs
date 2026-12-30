namespace TABIBK.Models.Patient;

public class BookingSelectionViewModel
{
    public int DoctorId { get; set; }

    public int ClinicId { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }
}