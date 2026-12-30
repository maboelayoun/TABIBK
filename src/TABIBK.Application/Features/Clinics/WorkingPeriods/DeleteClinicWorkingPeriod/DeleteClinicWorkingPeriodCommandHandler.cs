using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.DeleteClinicWorkingPeriod;

public class DeleteClinicWorkingPeriodCommandHandler
    : IRequestHandler<DeleteClinicWorkingPeriodCommand, bool>
{
    private readonly IClinicWorkingPeriodRepository _periodRepository;
    private readonly IClinicRepository _clinicRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public DeleteClinicWorkingPeriodCommandHandler(
        IClinicWorkingPeriodRepository periodRepository,
        IClinicRepository clinicRepository,
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _periodRepository = periodRepository;
        _clinicRepository = clinicRepository;
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(
        DeleteClinicWorkingPeriodCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Get logged-in user
        var userId = _currentUserService.UserId;

        if (!userId.HasValue)
            throw new UnauthorizedAccessException(
                "User is not authenticated.");

        // 2. Get doctor
        var doctor = await _doctorRepository.GetByUserIdAsync(
            userId.Value,
            cancellationToken);

        if (doctor == null)
            throw new KeyNotFoundException(
                "Doctor not found.");

        // 3. Get working period
        var period = await _periodRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (period == null)
            throw new KeyNotFoundException(
                "Working period not found.");

        // 4. Verify clinic ownership
        var clinic = await _clinicRepository.GetByIdAndDoctorIdAsync(
            period.ClinicId,
            doctor.Id,
            cancellationToken);

        if (clinic == null)
            throw new KeyNotFoundException(
                "Clinic not found.");

        // 5. Check if already inactive
        if (!period.IsActive)
            return true;

        // 6. Deactivate working period
        period.IsActive = false;

        // 7. Save
        await _periodRepository.UpdateAsync(
            period,
            cancellationToken);

        return true;
    }
}
