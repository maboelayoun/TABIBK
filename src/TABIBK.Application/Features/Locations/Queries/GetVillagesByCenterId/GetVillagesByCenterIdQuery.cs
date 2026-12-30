using MediatR;
using System.Collections.Generic;
using TABIBK.Application.Features.Locations.DTOs;

namespace TABIBK.Application.Features.Locations.Queries.GetVillagesByCenterId;

public record GetVillagesByCenterIdQuery(int CenterId)
    : IRequest<List<VillageDto>>;