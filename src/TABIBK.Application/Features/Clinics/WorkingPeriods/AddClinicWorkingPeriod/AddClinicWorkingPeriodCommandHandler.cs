using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.AddClinicWorkingPeriod;

public class AddClinicWorkingPeriodCommandHandler
    : IRequestHandler<AddClinicWorkingPeriodCommand, int>
{
    private readonly IClinicRepository _clinicRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IClinicWorkingPeriodRepository _periodRepository;
    private readonly ICurrentUserService _currentUserService;

    public AddClinicWorkingPeriodCommandHandler(
        IClinicRepository clinicRepository,
        IDoctorRepository doctorRepository,
        IClinicWorkingPeriodRepository periodRepository,
        ICurrentUserService currentUserService)
    {
        _clinicRepository = clinicRepository;
        _doctorRepository = doctorRepository;
        _periodRepository = periodRepository;
        _currentUserService = currentUserService;
    }

    public async Task<int> Handle(
        AddClinicWorkingPeriodCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Get current user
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
                "Clinic not found or access denied.");

        // 4. Check overlapping periods
        var hasOverlap = await _periodRepository.HasOverlapAsync(
      request.ClinicId,
      request.DayOfWeek,
      request.StartTime,
      request.EndTime,
      cancellationToken: cancellationToken);

        if (hasOverlap)
            throw new InvalidOperationException(
                "Working period overlaps with an existing period.");

        // 5. Create working period
        var period = new ClinicWorkingPeriod
        {
            ClinicId = request.ClinicId,
            DayOfWeek = request.DayOfWeek,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            IsActive = true
        };

        // 6. Save
        return await _periodRepository.AddAsync(
            period,
            cancellationToken);
    }
}