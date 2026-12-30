using System;

namespace TABIBK.Application.Features.Patients.GetMyPatients;

public class MyPatientDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? MobileNumber { get; set; }

    public bool IsAccountOwner { get; set; }
}