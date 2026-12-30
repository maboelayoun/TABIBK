using MediatR;
using System.Collections.Generic;
using TABIBK.Application.Features.Locations.DTOs;

namespace TABIBK.Application.Features.Locations.Queries.GetCentersByGovernorateId;

public record GetCentersByGovernorateIdQuery(int GovernorateId)
    : IRequest<List<CenterDto>>;
