using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.PatientClinics.GetAvailableSlots;
using TABIBK.Application.Features.PatientClinics.GetClinicDetails;

namespace TABIBK.API.Controllers;

[ApiController]
[Route("api/patient-clinics")]
[AllowAnonymous]
public class PatientClinicsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientClinicsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{clinicId:int}")]
    public async Task<IActionResult> GetClinicDetails(
        int clinicId,
        CancellationToken cancellationToken)
    {
        if (clinicId <= 0)
            return BadRequest("Invalid clinic ID.");

        var result = await _mediator.Send(
            new GetPatientClinicDetailsQuery(clinicId),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("{clinicId:int}/next-available")]
    public async Task<IActionResult> GetNextAvailable(
        int clinicId,
        CancellationToken cancellationToken)
    {
        if (clinicId <= 0)
            return BadRequest();

        var today = DateOnly.FromDateTime(DateTime.Today);

        for (int i = 0; i <= 90; i++)
        {
            var date = today.AddDays(i);

            var result = await _mediator.Send(
                new GetAvailableSlotsQuery(clinicId, date),
                cancellationToken);

            if (result is null)
                return NotFound("Clinic not found.");

            var slot = result.Slots
                .Where(s => s.IsAvailable)
                .OrderBy(s => s.StartTime)
                .FirstOrDefault();

            if (slot != null)
            {
                return Ok(new
                {
                    Date = date,
                    Slot = slot
                });
            }
        }

        return Ok(new
        {
            Date = (DateOnly?)null,
            Slot = (AvailableSlotDto?)null
        });
    }

    [HttpGet("{clinicId:int}/available-slots")]
    public async Task<IActionResult> GetAvailableSlots(
    int clinicId,
    [FromQuery] DateOnly date,
    CancellationToken cancellationToken)
    {
        if (clinicId <= 0 || date == default)
            return BadRequest("Invalid clinic ID or date.");

        var result = await _mediator.Send(
            new GetAvailableSlotsQuery(clinicId, date),
            cancellationToken);

        if (result is null)
            return NotFound("Clinic not found.");

        return Ok(result);
    }
}