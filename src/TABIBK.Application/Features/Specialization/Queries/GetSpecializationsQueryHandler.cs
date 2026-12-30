using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;

public class GetSpecializationsQueryHandler
    : IRequestHandler<
        GetSpecializationsQuery,
        List<Specialization>>
{
    private readonly ISpecializationRepository
        _repository;

    public GetSpecializationsQueryHandler(
        ISpecializationRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Specialization>>
        Handle(
            GetSpecializationsQuery request,
            CancellationToken cancellationToken)
    {

        var specializations = await _repository.GetAllAsync();

        return specializations
            .Where(s => s.IsActive)
            .OrderBy(s => s.NameAr).ToList();


       // return await _repository.GetAllAsync();
    }
}