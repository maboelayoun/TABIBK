using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.PatientClinics.GetAvailableSlots;
using TABIBK.Application.Features.PatientClinics.GetClinicDetails;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces;

public interface IClinicRepository
{
    Task AddAsync(
        Clinic clinic,
        CancellationToken cancellationToken = default);

    Task<Clinic?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<Clinic>> GetByDoctorIdAsync(
        int doctorId,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Clinic clinic,
        CancellationToken cancellationToken = default);
    Task DeleteAsync(
    int id,
    CancellationToken cancellationToken = default);

    Task<Clinic?> GetByIdAndDoctorIdAsync(
    int clinicId,
    int doctorId,
    CancellationToken cancellationToken = default);

    Task<PatientClinicDetailsDto?> GetPublicDetailsAsync(
    int clinicId,
    CancellationToken cancellationToken = default);

    Task<AvailableSlotsResponse?> GetAvailableSlotsAsync(
    int clinicId,
    DateOnly date,
    CancellationToken cancellationToken = default);
    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}