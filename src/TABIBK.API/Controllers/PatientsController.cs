using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.API.Models.Requests.Patients;
using TABIBK.Application.Features.PatientClinics.GetAvailableSlots;
using TABIBK.Application.Features.Patients;
using TABIBK.Application.Features.Patients.AddMyPatient;
using TABIBK.Application.Features.Patients.GetMyPatients;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Enums;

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
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<ActionResult<List<PatientDto>>> GetAll()
            => Ok(await _mediator.Send(new GetPatientsQuery()));

        // PUT api/Patients/5/status    body: { "id": 5, "isActive": false }
        [HttpPut("{id:int}/status")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> SetStatus(int id, [FromBody] SetPatientStatusCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id mismatch");

            var found = await _mediator.Send(command);
            return found ? NoContent() : NotFound(new { message = "المريض غير موجود" });
        }

        //    [HttpGet("{clinicId:int}/next-available")]
        //    public async Task<IActionResult> GetNextAvailable(
        //int clinicId,
        //[FromServices] IClinicRepository clinicRepository,
        //CancellationToken cancellationToken)
        //    {
        //        if (clinicId <= 0)
        //            return BadRequest("Invalid clinic ID.");

        //        var today = DateOnly.FromDateTime(DateTime.Today);

        //        // نبحث خلال 90 يومًا
        //        for (int i = 0; i <= 90; i++)
        //        {
        //            var date = today.AddDays(i);

        //            var result = await clinicRepository.GetAvailableSlotsAsync(
        //                clinicId,
        //                date,
        //                cancellationToken);

        //            if (result is null)
        //                return NotFound("Clinic not found.");

        //            var firstAvailable = result.Slots
        //                .Where(s => s.IsAvailable)
        //                .OrderBy(s => s.StartTime)
        //                .FirstOrDefault();

        //            if (firstAvailable is not null)
        //            {
        //                return Ok(new
        //                {
        //                    Date = date,
        //                    Slot = firstAvailable
        //                });
        //            }
        //        }

        //        return Ok(new
        //        {
        //            Date = (DateOnly?)null,
        //            Slot = (AvailableSlotDto?)null
        //        });
        //    }

        [HttpGet("my")]
        [Authorize(Roles = nameof(UserRole.Patient))]
        public async Task<IActionResult> GetMyPatients(
       CancellationToken cancellationToken)
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var result = await _mediator.Send(
                new GetMyPatientsQuery(userId),
                cancellationToken);

            return Ok(result);
        }


        [HttpPost("my")]
        [Authorize(Roles = nameof(UserRole.Patient))]
        public async Task<IActionResult> AddMyPatient(
       [FromBody] AddMyPatientRequest request,
       CancellationToken cancellationToken)
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(request.FullName))
                return BadRequest("Patient name is required.");

            var command = new AddMyPatientCommand
            {
                UserId = userId,
                FullName = request.FullName,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                MobileNumber = request.MobileNumber
            };

            var patientId = await _mediator.Send(
                command,
                cancellationToken);

            return Ok(new { PatientId = patientId });
        }
    }
}
