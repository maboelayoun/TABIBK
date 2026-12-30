using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Clinics.DeleteClinic;

public class DeleteClinicCommandHandler
    : IRequestHandler<DeleteClinicCommand, bool>
{
    private readonly IClinicRepository _clinicRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public DeleteClinicCommandHandler(
        IClinicRepository clinicRepository,
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _clinicRepository = clinicRepository;
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(
        DeleteClinicCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Get current user
        var userId = _currentUserService.UserId;

        if (!userId.HasValue)
            throw new UnauthorizedAccessException(
                "User is not authenticated.");

        // 2. Get doctor
        var doctor = await _doctorRepository
            .GetByUserIdAsync(
                userId.Value,
                cancellationToken);

        if (doctor == null)
            throw new KeyNotFoundException(
                "Doctor not found.");

        // 3. Get clinic and verify ownership
        var clinic = await _clinicRepository
            .GetByIdAndDoctorIdAsync(
                request.ClinicId,
                doctor.Id,
                cancellationToken);

        if (clinic == null)
            throw new KeyNotFoundException(
                "Clinic not found.");

        // 4. Soft Delete
        clinic.IsActive = false;

        // 5. Save changes
        await _clinicRepository.DeleteAsync(
            clinic.Id,
            cancellationToken);
        await _clinicRepository.SaveChangesAsync();
        return true;
    }
}