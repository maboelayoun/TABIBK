namespace TABIBK.Models.Patient;

public class AddBookingPatientViewModel
{
    public string FullName { get; set; } = string.Empty;

    public string? MobileNumber { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }
}