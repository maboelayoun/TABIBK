using MediatR;

namespace TABIBK.Application.Features.Clinics.DeleteClinic;

public record DeleteClinicCommand(int ClinicId)
    : IRequest<bool>;