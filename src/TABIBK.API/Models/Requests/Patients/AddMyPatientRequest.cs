using System;

namespace TABIBK.API.Models.Requests.Patients;

public class AddMyPatientRequest
{
    public string FullName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? MobileNumber { get; set; }
}