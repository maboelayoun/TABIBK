using MediatR;
using System.Collections.Generic;
using TABIBK.Application.Features.Locations.DTOs;

namespace TABIBK.Application.Features.Locations.Queries.GetGovernorates;

public record GetGovernoratesQuery()
    : IRequest<List<GovernorateDto>>;