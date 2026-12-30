using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Doctors.SearchDoctors;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Models.Common;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly ApplicationDbContext _context;
        public DoctorRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Doctor doctor)
        {
           await _context.Doctors.AddAsync(doctor);
        }

        public async Task<Doctor> GetByIdAsync(int id)
        {
            return  await _context.Doctors.FirstOrDefaultAsync(x=>x.Id == id);
        }
        public async Task<List<Doctor>> GetAllWithDetailsAsync()
        {
            return await _context.Doctors
                .AsNoTracking()
                .Include(d => d.User)
                .Include(d => d.Specialization)
                .OrderBy(d => d.User.FullName)
                .ToListAsync();
        }
        public async Task<Doctor?> GetByIdWithUserAsync(int id)
        {
            return await _context.Doctors
                .Include(d => d.User)                         // من غير AsNoTracking
                .FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task<Doctor?> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
        {
            return await _context.Doctors
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);
        }
        public async Task<PagedResult<DoctorSearchResultDto>> SearchAsync(
      SearchDoctorsQuery request,
      CancellationToken cancellationToken = default)
        {
            var page = Math.Max(1, request.Page);
            var pageSize = Math.Clamp(request.PageSize, 5, 100);

            // Active clinics with active and verified doctors
            var query = _context.Clinics
                .AsNoTracking()
                .Where(c =>
                    c.IsActive &&
                    c.Doctor.User.IsActive &&
                    c.Doctor.User.IsVerified);

            // Doctor Name
            if (!string.IsNullOrWhiteSpace(request.DoctorName))
            {
                var name = request.DoctorName.Trim();

                query = query.Where(c =>
                    c.Doctor.User.FullName.Contains(name));
            }

            // Specialization
            if (request.SpecialtyId.HasValue)
            {
                query = query.Where(c =>
                    c.Doctor.SpecializationId == request.SpecialtyId.Value);
            }

            // Governorate
            if (request.GovernorateId.HasValue)
            {
                query = query.Where(c =>
                    c.GovernorateId == request.GovernorateId.Value);
            }

            // District
            if (request.DistrictId.HasValue)
            {
                query = query.Where(c =>
                    c.DistrictId == request.DistrictId.Value);
            }

            // Village
            if (request.VillageId.HasValue)
            {
                query = query.Where(c =>
                    c.VillageId == request.VillageId.Value);
            }

            // One clinic per doctor when displaying home doctors.
            // Apply this AFTER filtering so the selected clinic matches the filters.
            if (request.DistinctDoctors)
            {
                var matchingClinics = query;

                query = query.Where(c =>
                    c.Id == matchingClinics
                        .Where(x => x.DoctorId == c.DoctorId)
                        .OrderBy(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefault());
            }

            // Count AFTER filtering and distinct selection
            var totalCount = await query.CountAsync(cancellationToken);

            // Prevent requesting a page beyond the available results
            var totalPages = Math.Max(
                1,
                (int)Math.Ceiling(totalCount / (double)pageSize));

            page = Math.Min(page, totalPages);

            // Database pagination and projection
            var results = await query
                .OrderBy(c => c.Doctor.User.FullName)
                .ThenBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new DoctorSearchResultDto
                {
                    DoctorId = c.DoctorId,
                    FullName = c.Doctor.User.FullName,
                    ImageUrl = c.Doctor.ProfileImage,

                    SpecializationName = c.Doctor.Specialization != null
                        ? c.Doctor.Specialization.NameAr
                        : string.Empty,

                    ClinicId = c.Id,
                    ClinicName = c.Name,
                    ClinicAddress = c.Address,
                    ConsultationFee = c.ConsultationFee,

                    GovernorateName = c.Governorate.NameAr,

                    DistrictName = c.District != null
                        ? c.District.NameAr
                        : null,

                    VillageName = c.Village != null
                        ? c.Village.NameAr
                        : null
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<DoctorSearchResultDto>
            {
                Items = results,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
