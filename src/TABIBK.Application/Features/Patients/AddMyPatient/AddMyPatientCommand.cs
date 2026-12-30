using MediatR;
using System;

namespace TABIBK.Application.Features.Patients.AddMyPatient;

public record AddMyPatientCommand : IRequest<int>
{
    public int UserId { get; init; }

    public string FullName { get; init; } = string.Empty;

    public DateTime? DateOfBirth { get; init; }

    public string? Gender { get; init; }

    public string? MobileNumber { get; init; }
}