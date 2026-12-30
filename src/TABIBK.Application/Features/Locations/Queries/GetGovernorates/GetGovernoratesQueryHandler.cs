using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Locations.DTOs;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Locations.Queries.GetGovernorates;

public class GetGovernoratesQueryHandler
    : IRequestHandler<GetGovernoratesQuery, List<GovernorateDto>>
{
    private readonly IGovernorateRepository _repository;

    public GetGovernoratesQueryHandler(
        IGovernorateRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GovernorateDto>> Handle(
        GetGovernoratesQuery request,
        CancellationToken cancellationToken)
    {
        var governorates = await _repository.GetAllAsync(
            cancellationToken);

        return governorates
            .Select(x => new GovernorateDto
            {
                Id = x.Id,
                Name = x.NameAr
            })
            .ToList();
    }
}