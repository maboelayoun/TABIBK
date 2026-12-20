using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TABIBK.Application.Features.Specializations.DeleteSpecialization;
using TABIBK.Application.Features.Specializations.UpdateSpecialization;

[ApiController]
[Route("api/[controller]")]
public class SpecializationsController
    : ControllerBase
{
    private readonly IMediator _mediator;

    public SpecializationsController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
      [FromForm] CreateSpecializationCommand command)
    {
        var id =
            await _mediator.Send(command);

        return Ok(id);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result =
            await _mediator.Send(
                new GetSpecializationsQuery());

        return Ok(result);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
    int id,
    [FromForm]  UpdateSpecializationCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        await _mediator.Send(command);

        return NoContent();
    }



    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
    int id)
    {
        await _mediator.Send(
            new DeleteSpecializationCommand(id));

        return NoContent();
    }
}