using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Clinics.CreateClinic;
using TABIBK.Application.Features.Clinics.DeleteClinic;
using TABIBK.Application.Features.Clinics.GetClinicById;
using TABIBK.Application.Features.Clinics.GetMyClinics;
using TABIBK.Application.Features.Clinics.UpdateClinc;
using TABIBK.Application.Features.Clinics.WorkingPeriods.AddClinicWorkingPeriod;
using TABIBK.Application.Features.Clinics.WorkingPeriods.DeleteClinicWorkingPeriod;
using TABIBK.Application.Features.Clinics.WorkingPeriods.GetClinicWorkingPeriods;
using TABIBK.Application.Features.Clinics.WorkingPeriods.UpdateClinicWorkingPeriod;
using TABIBK.Domain.Enums;

namespace TABIBK.API.Controllers
{
    [Authorize(Roles = nameof(UserRole.Doctor))]
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ClinicsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        // [Authorize(Roles = "Doctor")]
        [HttpPost]
        public async Task<IActionResult> Create(
    [FromBody] CreateClinicCommand command)
        {
            var clinicId = await _mediator.Send(command);

            return Ok(new
            {
                ClinicId = clinicId,
                Message = "Clinic created successfully."
            });
        }

        //[Authorize]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyClinics(
                   CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetMyClinicsQuery(),
                cancellationToken);

            return Ok(result);
        }
        //[Authorize]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
    int id,
    CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetClinicByIdQuery(id),
                cancellationToken);

            return Ok(result);
        }

        [HttpPut("{id:int}")]
       // [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateClinicCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id mismatch");

            await _mediator.Send(command);

            return NoContent();
        }


        //[Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
               int id,
               CancellationToken cancellationToken)
        {
            await _mediator.Send(
                new DeleteClinicCommand(id),
                cancellationToken);

            return NoContent();
        }


        [Authorize(Roles = "Doctor")]
        [HttpPost("{clinicId:int}/working-periods")]
        public async Task<IActionResult> AddWorkingPeriod(
    int clinicId,
    [FromBody] AddClinicWorkingPeriodCommand command,
    CancellationToken cancellationToken)
        {
            if (clinicId != command.ClinicId)
                return BadRequest("ClinicId mismatch.");

            var id = await _mediator.Send(
                command,
                cancellationToken);

            return Ok(new
            {
                Id = id,
                Message = "Working period added successfully."
            });
        }
        [Authorize(Roles = "Doctor")]
        [HttpGet("{clinicId:int}/working-periods")]
        public async Task<IActionResult> GetWorkingPeriods(
    int clinicId,
    CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetClinicWorkingPeriodsQuery(clinicId),
                cancellationToken);

            return Ok(result);
        }

        [Authorize(Roles = "Doctor")]
        [HttpPut("{clinicId:int}/working-periods/{id:int}")]
        public async Task<IActionResult> UpdateWorkingPeriod(
    int clinicId,
    int id,
    [FromBody] UpdateClinicWorkingPeriodCommand command,
    CancellationToken cancellationToken)
        {
            if (clinicId != command.ClinicId || id != command.Id)
                return BadRequest("Route IDs do not match request body.");

            await _mediator.Send(
                command,
                cancellationToken);

            return NoContent();
        }

        [HttpDelete("working-periods/{id:int}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> DeleteWorkingPeriod(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new DeleteClinicWorkingPeriodCommand
                {
                    Id = id
                },
                cancellationToken);

            return Ok(new
            {
                Success = result,
                Message = "Working period deleted successfully."
            });
        }

    }


}
