using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Clinics.WorkingPeriods.DTOs;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.GetClinicWorkingPeriods;

public class GetClinicWorkingPeriodsQueryHandler
    : IRequestHandler<
        GetClinicWorkingPeriodsQuery,
        List<ClinicWorkingPeriodDto>>
{
    private readonly IClinicWorkingPeriodRepository _periodRepository;
    private readonly IClinicRepository _clinicRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetClinicWorkingPeriodsQueryHandler(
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

    public async Task<List<ClinicWorkingPeriodDto>> Handle(
        GetClinicWorkingPeriodsQuery request,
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

        // 4. Get working periods
        var periods = await _periodRepository.GetByClinicIdAsync(
            request.ClinicId,
            cancellationToken);

        // 5. Map to DTO
        return periods.Select(x => new ClinicWorkingPeriodDto
        {
            Id = x.Id,
            ClinicId = x.ClinicId,
            DayOfWeek = x.DayOfWeek,
            StartTime = x.StartTime,
            EndTime = x.EndTime,
            IsActive = x.IsActive
        }).ToList();
    }
}