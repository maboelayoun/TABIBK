using MediatR;
using System;

namespace TABIBK.Application.Features.PatientClinics.GetAvailableSlots;

public record GetAvailableSlotsQuery(
    int ClinicId,
    DateOnly Date
) : IRequest<AvailableSlotsResponse?>;