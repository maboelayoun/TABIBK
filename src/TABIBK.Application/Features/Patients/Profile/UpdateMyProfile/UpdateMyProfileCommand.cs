using MediatR;
using System;

namespace TABIBK.Application.Features.Patients.Profile.UpdateMyProfile;

public record UpdateMyProfileCommand(
    int UserId,
    string FullName,
    string? Email,
    DateTime? DateOfBirth,
    string? Gender
) : IRequest<bool>;