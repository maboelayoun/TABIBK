using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;

public class CreateSpecializationCommandHandler
    : IRequestHandler<CreateSpecializationCommand, int>
{
    private readonly ISpecializationRepository
        _repository;

    public CreateSpecializationCommandHandler(
        ISpecializationRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(
        CreateSpecializationCommand request,
        CancellationToken cancellationToken)
    {
        var specialization = new Specialization
        {
            NameAr = request.NameAr,
            NameEn = request.NameEn,
            IconUrl = request.IconUrl,
            IsActive =true
        };

        await _repository.AddAsync(
            specialization);

        await _repository.SaveChangesAsync();

        return specialization.Id;
    }
}