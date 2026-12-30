namespace TABIBK.Models.Patient;

public class MyPatientViewModel
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public bool IsAccountOwner { get; set; }

    public string? MobileNumber { get; set; }
}