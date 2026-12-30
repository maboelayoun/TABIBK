using System;

namespace TABIBK.API.Models.Requests.Patients;

public class UpdateMyProfileRequest
{
    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }
}