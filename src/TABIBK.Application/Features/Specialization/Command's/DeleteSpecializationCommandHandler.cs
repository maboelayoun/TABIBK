using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Specializations.DeleteSpecialization;

public class DeleteSpecializationCommandHandler
    : IRequestHandler<DeleteSpecializationCommand, bool>
{
    private readonly ISpecializationRepository _repository;

    public DeleteSpecializationCommandHandler(
        ISpecializationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteSpecializationCommand request,
        CancellationToken cancellationToken)
    {
        var specialization =
            await _repository.GetByIdAsync(request.Id);

        if (specialization is null)
            throw new Exception("Specialization not found");

        specialization.IsActive = false;

        await _repository.SaveChangesAsync();

        return true;
    }
}