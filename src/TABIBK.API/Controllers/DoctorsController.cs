using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Clinics.GetClinicById;
using TABIBK.Application.Features.Doctors;
using TABIBK.Application.Features.Doctors.SearchDoctors;

namespace TABIBK.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Admin")]   
    public class DoctorsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DoctorsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<DoctorDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetDoctorsQuery());
            return Ok(result);
        }



        // PUT api/Doctors/5/status    body: { "isActive": false }
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> SetStatus(int id, [FromBody] SetDoctorStatusRequest body)
        {
            var found = await _mediator.Send(new SetDoctorStatusCommand(id, body.IsActive));
            return found ? NoContent() : NotFound(new { message = "الطبيب غير موجود" });
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
      [FromQuery] SearchDoctorsQuery query)
        {
            var result = await _mediator.Send(query);

            return Ok(result);
        }
    }
}

