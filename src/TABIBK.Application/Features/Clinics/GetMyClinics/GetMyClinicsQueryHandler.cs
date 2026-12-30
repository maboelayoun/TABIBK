using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Clinics.DTOs;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Features.Clinics.GetMyClinics;

public class GetMyClinicsQueryHandler
    : IRequestHandler<GetMyClinicsQuery, List<ClinicDto>>
{
    private readonly IClinicRepository _clinicRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetMyClinicsQueryHandler(
        IClinicRepository clinicRepository,
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _clinicRepository = clinicRepository;
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<List<ClinicDto>> Handle(
        GetMyClinicsQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Get logged-in user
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

        // 3. Get doctor's clinics
        var clinics = await _clinicRepository
            .GetByDoctorIdAsync(
                doctor.Id,
                cancellationToken);

        // 4. Map to DTO
        return clinics.Select(c => new ClinicDto
        {
            Id = c.Id,
            Name = c.Name,
            GovernorateId = c.GovernorateId,
            DistrictId = c.DistrictId,
            VillageId = c.VillageId,
            Address = c.Address,
            PhoneNumber = c.PhoneNumber,
            ConsultationFee = c.ConsultationFee,
            PatientsPerHour = c.PatientsPerHour,
            Latitude = c.Latitude,
            Longitude = c.Longitude,
            IsActive = c.IsActive
        }).ToList();
    }
}