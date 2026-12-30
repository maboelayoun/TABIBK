using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Clinics.DTOs;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Clinics.GetClinicById;

public class GetClinicByIdQueryHandler
    : IRequestHandler<GetClinicByIdQuery, ClinicDto>
{
    private readonly IClinicRepository _clinicRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetClinicByIdQueryHandler(
        IClinicRepository clinicRepository,
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _clinicRepository = clinicRepository;
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ClinicDto> Handle(
        GetClinicByIdQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Get logged-in user
        var userId = _currentUserService.UserId;

        if (!userId.HasValue)
        {
            throw new UnauthorizedAccessException(
                "User is not authenticated.");
        }

        // 2. Get doctor by UserId
        var doctor = await _doctorRepository.GetByUserIdAsync(
            userId.Value,
            cancellationToken);

        if (doctor == null)
        {
            throw new KeyNotFoundException(
                "Doctor not found.");
        }

        // 3. Get clinic and verify ownership
        var clinic = await _clinicRepository.GetByIdAndDoctorIdAsync(
            request.ClinicId,
            doctor.Id,
            cancellationToken);

        if (clinic == null)
        {
            throw new KeyNotFoundException(
                "Clinic not found.");
        }

        // 4. Map Clinic to ClinicDto
        return new ClinicDto
        {
            Id = clinic.Id,
            Name = clinic.Name,

            GovernorateId = clinic.GovernorateId,
            DistrictId = clinic.DistrictId,
            VillageId = clinic.VillageId,

            Address = clinic.Address,
            PhoneNumber = clinic.PhoneNumber,
            ConsultationFee = clinic.ConsultationFee,
            PatientsPerHour = clinic.PatientsPerHour,
            Latitude = clinic.Latitude,
            Longitude = clinic.Longitude,
            IsActive = clinic.IsActive
        };
    }
}