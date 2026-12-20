using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using TABIBK.Application.Features.Patients;

namespace TABIBK.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   // [Authorize(Roles = "Admin")]
    public class PatientsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PatientsController(IMediator mediator) => _mediator = mediator;

        // GET api/Patients
        [HttpGet]
        public async Task<ActionResult<List<PatientDto>>> GetAll()
            => Ok(await _mediator.Send(new GetPatientsQuery()));

        // PUT api/Patients/5/status    body: { "id": 5, "isActive": false }
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> SetStatus(int id, [FromBody] SetPatientStatusCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id mismatch");

            var found = await _mediator.Send(command);
            return found ? NoContent() : NotFound(new { message = "المريض غير موجود" });
        }
    }
}
