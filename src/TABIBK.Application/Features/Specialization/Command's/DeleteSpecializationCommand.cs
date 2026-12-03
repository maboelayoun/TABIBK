using MediatR;

namespace TABIBK.Application.Features.Specializations.DeleteSpecialization;

public record DeleteSpecializationCommand(
    int Id
) : IRequest<bool>;