using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Locations.Queries.GetCentersByGovernorateId;
using TABIBK.Application.Features.Locations.Queries.GetGovernorates;
using TABIBK.Application.Features.Locations.Queries.GetVillagesByCenterId;

namespace TABIBK.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LocationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("governorates")]
    public async Task<IActionResult> GetGovernorates(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetGovernoratesQuery(),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("centers/{governorateId:int}")]
    public async Task<IActionResult> GetCenters(
    int governorateId,
    CancellationToken cancellationToken)
    {
        if (governorateId <= 0)
            return BadRequest("Invalid GovernorateId.");

        var result = await _mediator.Send(
            new GetCentersByGovernorateIdQuery(governorateId),
            cancellationToken);

        return Ok(result);
    }
    [HttpGet("villages/{centerId:int}")]
    public async Task<IActionResult> GetVillages(
    int centerId,
    CancellationToken cancellationToken)
    {
        if (centerId <= 0)
            return BadRequest("Invalid CenterId.");

        var result = await _mediator.Send(
            new GetVillagesByCenterIdQuery(centerId),
            cancellationToken);

        return Ok(result);
    }
}