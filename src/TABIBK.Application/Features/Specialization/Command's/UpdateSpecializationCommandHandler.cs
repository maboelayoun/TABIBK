using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Specializations.UpdateSpecialization;

public class UpdateSpecializationCommandHandler
    : IRequestHandler<UpdateSpecializationCommand, bool>
{
    private readonly ISpecializationRepository _repository;

    public UpdateSpecializationCommandHandler(
        ISpecializationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        UpdateSpecializationCommand request,
        CancellationToken cancellationToken)
    {
        var specialization =
            await _repository.GetByIdAsync(request.Id);

        if (specialization is null)
            throw new Exception("Specialization not found");

        specialization.NameAr = request.NameAr;
        specialization.NameEn = request.NameEn;
        specialization.UpdatedDate = DateTime.Now;
        specialization.IsActive = request.IsActive;
        specialization.IconUrl = request.IconUrl;

        await _repository.SaveChangesAsync();

        return true;
    }
}