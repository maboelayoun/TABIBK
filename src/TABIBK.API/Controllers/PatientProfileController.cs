using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.API.Models.Requests.Patients;
using TABIBK.Application.Features.Patients.Profile.GetMyProfile;
using TABIBK.Application.Features.Patients.Profile.UpdateMyProfile;

namespace TABIBK.API.Controllers;

[ApiController]
[Route("api/patient-profile")]
[Authorize(Roles = "Patient")]
public class PatientProfileController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientProfileController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile(
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _mediator.Send(
            new GetMyProfileQuery(userId),
            cancellationToken);

        if (result is null)
            return NotFound(new
            {
                message = "الملف الشخصي غير موجود."
            });

        return Ok(result);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile(
    [FromBody] UpdateMyProfileRequest request,
    CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest(new
            {
                message = "يرجى إدخال الاسم."
            });

        try
        {
            var updated = await _mediator.Send(
                new UpdateMyProfileCommand(
                    userId,
                    request.FullName,
                    request.Email,
                    request.DateOfBirth,
                    request.Gender),
                cancellationToken);

            if (!updated)
                return NotFound(new
                {
                    message = "الملف الشخصي غير موجود."
                });

            return Ok(new
            {
                message = "تم تحديث البيانات الشخصية بنجاح."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}