using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.PatientClinics.GetAvailableSlots;
using TABIBK.Application.Features.PatientClinics.GetClinicDetails;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class ClinicRepository : IClinicRepository
{
    private readonly ApplicationDbContext _context;

    public ClinicRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // Add Clinic
    public async Task AddAsync(
        Clinic clinic,
        CancellationToken cancellationToken = default)
    {
        await _context.Clinics.AddAsync(
            clinic,
            cancellationToken);
    }

    // Get Clinic By Id
    public async Task<Clinic?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Clinics
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    // Get All Clinics By Doctor
    public async Task<List<Clinic>> GetByDoctorIdAsync(
        int doctorId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Clinics
            .AsNoTracking()
            .Where(x => x.DoctorId == doctorId)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    // Update Clinic
    public Task UpdateAsync(
        Clinic clinic,
        CancellationToken cancellationToken = default)
    {
        _context.Clinics.Update(clinic);

        return Task.CompletedTask;
    }

    // Soft Delete Clinic
    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (clinic is null)
        {
            throw new KeyNotFoundException(
                "Clinic not found.");
        }

        clinic.IsActive = false;
    }
    public async Task<Clinic?> GetByIdAndDoctorIdAsync(
    int clinicId,
    int doctorId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Clinics
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == clinicId &&
                     c.DoctorId == doctorId,
                cancellationToken);
    }

    public async Task<PatientClinicDetailsDto?> GetPublicDetailsAsync(
    int clinicId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Clinics
            .AsNoTracking()
            .Where(c =>
                c.Id == clinicId &&
                c.IsActive &&
                c.Doctor.User.IsActive &&
                c.Doctor.User.IsVerified)
            .Select(c => new PatientClinicDetailsDto
            {
                ClinicId = c.Id,
                DoctorId = c.DoctorId,

                DoctorName = c.Doctor.User.FullName,
                DoctorImageUrl = c.Doctor.ProfileImage,

                SpecializationName = c.Doctor.Specialization != null
                    ? c.Doctor.Specialization.NameAr
                    : string.Empty,

                ClinicName = c.Name,
                ClinicAddress = c.Address,
                ConsultationFee = c.ConsultationFee,

                GovernorateName = c.Governorate.NameAr,

                DistrictName = c.District != null
                    ? c.District.NameAr
                    : null,

                VillageName = c.Village != null
                    ? c.Village.NameAr
                    : null,

                Latitude = c.Latitude,
                Longitude = c.Longitude
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<AvailableSlotsResponse?> GetAvailableSlotsAsync(
    int clinicId,
    DateOnly date,
    CancellationToken cancellationToken = default)
    {
        // 1. Validate clinic
        var clinic = await _context.Clinics
            .AsNoTracking()
            .Where(c =>
                c.Id == clinicId &&
                c.IsActive &&
                c.Doctor.User.IsActive &&
                c.Doctor.User.IsVerified)
            .Select(c => new
            {
                c.Id,
                c.PatientsPerHour
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (clinic is null)
            return null;

        var result = new AvailableSlotsResponse
        {
            Date = date
        };

        if (clinic.PatientsPerHour <= 0)
            return result;

        // 2. Load working periods for selected day
        var workingPeriods = await _context.ClinicWorkingPeriods
            .AsNoTracking()
            .Where(p =>
                p.ClinicId == clinicId &&
                p.IsActive &&
                p.DayOfWeek == date.DayOfWeek)
            .OrderBy(p => p.StartTime)
            .ToListAsync(cancellationToken);

        if (workingPeriods.Count == 0)
            return result;

        // 3. Load existing TimeSlots
        var timeSlots = await _context.TimeSlots
            .AsNoTracking()
            .Where(s =>
                s.ClinicId == clinicId &&
                s.SlotDate == date)
            .ToListAsync(cancellationToken);

        // 4. Load booking counts per TimeSlot
        var slotIds = timeSlots.Select(s => s.Id).ToList();

        var bookingCounts = await _context.Appointments
            .AsNoTracking()
            .Where(a =>
                slotIds.Contains(a.TimeSlotId) &&
                a.Status != AppointmentStatus.Cancelled)
            .GroupBy(a => a.TimeSlotId)
            .Select(g => new
            {
                TimeSlotId = g.Key,
                Count = g.Count()
            })
            .ToDictionaryAsync(
                x => x.TimeSlotId,
                x => x.Count,
                cancellationToken);

        // 5. Generate hourly slots
        foreach (var period in workingPeriods)
        {
            var start = period.StartTime;

            while (start.AddHours(1) <= period.EndTime)
            {
                var end = start.AddHours(1);

                // Skip past hours
                var slotStartDateTime = date.ToDateTime(start);

                if (slotStartDateTime <= DateTime.Now)
                {
                    start = end;
                    continue;
                }

                var existingSlot = timeSlots.FirstOrDefault(s =>
                    s.StartTime == start &&
                    s.EndTime == end);

                // Blocked slots must not be bookable
                if (existingSlot?.Status == TimeSlotStatus.Blocked)
                {
                    start = end;
                    continue;
                }

                var bookedCount = 0;

                if (existingSlot is not null)
                {
                    bookingCounts.TryGetValue(
                        existingSlot.Id,
                        out bookedCount);
                }

                result.Slots.Add(new AvailableSlotDto
                {
                    TimeSlotId = existingSlot?.Id,
                    StartTime = start,
                    EndTime = end,
                    Capacity = clinic.PatientsPerHour,
                    BookedCount = bookedCount
                });

                start = end;
            }
        }

        return result;
    }
    // Save Changes
    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(
            cancellationToken);
    }
}