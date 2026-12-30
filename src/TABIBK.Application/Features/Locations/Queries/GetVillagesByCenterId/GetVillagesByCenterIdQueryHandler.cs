using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Locations.DTOs;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Locations.Queries.GetVillagesByCenterId;

public class GetVillagesByCenterIdQueryHandler
    : IRequestHandler<GetVillagesByCenterIdQuery, List<VillageDto>>
{
    private readonly IVillageRepository _repository;

    public GetVillagesByCenterIdQueryHandler(
        IVillageRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<VillageDto>> Handle(
        GetVillagesByCenterIdQuery request,
        CancellationToken cancellationToken)
    {
        var villages = await _repository.GetByCenterIdAsync(
            request.CenterId,
            cancellationToken);

        return villages.Select(x => new VillageDto
        {
            Id = x.Id,
            Name = x.NameAr
        }).ToList();
    }
}