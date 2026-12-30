using System;

namespace TABIBK.Application.Features.Patients.Profile.GetMyProfile;

public class MyProfileDto
{
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string? Email { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }
}