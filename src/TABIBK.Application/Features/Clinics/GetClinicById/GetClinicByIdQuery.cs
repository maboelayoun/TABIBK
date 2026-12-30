using MediatR;
using TABIBK.Application.Features.Clinics.DTOs;

namespace TABIBK.Application.Features.Clinics.GetClinicById;

public record GetClinicByIdQuery(int ClinicId)
    : IRequest<ClinicDto>;