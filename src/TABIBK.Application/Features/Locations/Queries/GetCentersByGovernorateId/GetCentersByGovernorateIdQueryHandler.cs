using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Locations.DTOs;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Locations.Queries.GetCentersByGovernorateId;

public class GetCentersByGovernorateIdQueryHandler
    : IRequestHandler<GetCentersByGovernorateIdQuery, List<CenterDto>>
{
    private readonly ICenterRepository _repository;

    public GetCentersByGovernorateIdQueryHandler(
        ICenterRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CenterDto>> Handle(
        GetCentersByGovernorateIdQuery request,
        CancellationToken cancellationToken)
    {
        var centers = await _repository.GetByGovernorateIdAsync(
            request.GovernorateId,
            cancellationToken);

        return centers.Select(x => new CenterDto
        {
            Id = x.Id,
            Name = x.NameAr
        }).ToList();
    }
}