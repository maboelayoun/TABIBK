using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.UpdateClinicWorkingPeriod;

public class UpdateClinicWorkingPeriodCommandHandler
    : IRequestHandler<UpdateClinicWorkingPeriodCommand, bool>
{
    private readonly IClinicWorkingPeriodRepository _periodRepository;
    private readonly IClinicRepository _clinicRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public UpdateClinicWorkingPeriodCommandHandler(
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
        UpdateClinicWorkingPeriodCommand request,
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
            throw new KeyNotFoundException("Doctor not found.");

        // 3. Verify clinic ownership
        var clinic = await _clinicRepository.GetByIdAndDoctorIdAsync(
            request.ClinicId,
            doctor.Id,
            cancellationToken);

        if (clinic == null)
            throw new KeyNotFoundException(
                "Clinic not found.");

        // 4. Get working period
        var period = await _periodRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (period == null || period.ClinicId != request.ClinicId)
            throw new KeyNotFoundException(
                "Working period not found.");

        // 5. Check overlap only when activating
        if (request.IsActive)
        {
            var hasOverlap = await _periodRepository.HasOverlapAsync(
                request.ClinicId,
                request.DayOfWeek,
                request.StartTime,
                request.EndTime,
                excludePeriodId: request.Id,
                cancellationToken: cancellationToken);

            if (hasOverlap)
                throw new InvalidOperationException(
                    "Working period overlaps with an existing period.");
        }

        // 6. Update period
        period.DayOfWeek = request.DayOfWeek;
        period.StartTime = request.StartTime;
        period.EndTime = request.EndTime;
        period.IsActive = request.IsActive;

        // 7. Save
        await _periodRepository.UpdateAsync(
            period,
            cancellationToken);

        return true;
    }
}