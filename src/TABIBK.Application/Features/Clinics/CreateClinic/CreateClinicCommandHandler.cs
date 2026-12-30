using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Features.Clinics.CreateClinic;

public class CreateClinicCommandHandler
    : IRequestHandler<CreateClinicCommand, int>
{
    private readonly IClinicRepository _clinicRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ICurrentUserService _currentUserService;

    public CreateClinicCommandHandler(
        IClinicRepository clinicRepository,
        IDoctorRepository doctorRepository,
        ICurrentUserService currentUserService)
    {
        _clinicRepository = clinicRepository;
        _doctorRepository = doctorRepository;
        _currentUserService = currentUserService;
    }

    public async Task<int> Handle(
        CreateClinicCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Get logged-in UserId
        var userId = _currentUserService.UserId;

        if (!userId.HasValue)
        {
            throw new UnauthorizedAccessException(
                "User is not authenticated.");
        }

        // 2. Get Doctor by UserId
        var doctor = await _doctorRepository
            .GetByUserIdAsync(
                userId.Value,
                cancellationToken);

        if (doctor is null)
        {
            throw new KeyNotFoundException(
                "Doctor profile not found.");
        }

        // 3. Create Clinic
        var clinic = new Clinic
        {
            DoctorId = doctor.Id,

            Name = request.Name,

            GovernorateId = request.GovernorateId,
            DistrictId = request.DistrictId,
            VillageId = request.VillageId,

            Address = request.Address,
            PhoneNumber = request.PhoneNumber,

            ConsultationFee = request.ConsultationFee,
            PatientsPerHour = request.PatientsPerHour,

            Latitude = request.Latitude,
            Longitude = request.Longitude,

            IsActive = true
        };

        // 4. Add Clinic
        await _clinicRepository.AddAsync(
            clinic,
            cancellationToken);

        // 5. Save Changes
        await _clinicRepository.SaveChangesAsync(
            cancellationToken);

        // 6. Return ClinicId
        return clinic.Id;
    }
}