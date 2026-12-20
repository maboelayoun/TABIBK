using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories
{
    public class DoctorRequestRepository
     : IDoctorRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public DoctorRequestRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            DoctorRequest request)
        {
            await _context.DoctorRequests
                .AddAsync(request);
        }

        public async Task<DoctorRequest?> GetByIdAsync(
            int id)
        {
            return await _context.DoctorRequests
                .FindAsync(id);
        }
      
        public async Task<DoctorRequest?> GetByPhoneAsync(string PhoneNumber)
        {
            return await _context.DoctorRequests
                .Where(x => x.PhoneNumber == PhoneNumber).OrderByDescending(x=>x.CreatedDate).FirstOrDefaultAsync();
        }

        public async Task<List<DoctorRequest>> GetPendingAsync()
        {
            return await _context.DoctorRequests
                 .AsNoTracking()
                 .Include(r => r.Specialization)
                 .Where(r => r.Status == DoctorRequestStatus.Pending && r.IsEmailVerified)
                 .OrderByDescending(r => r.CreatedDate)
                 .ToListAsync();
        }
        public async Task<DoctorRequest?> GetByIdWithSpecializationAsync(int id)
        {
            return await _context.DoctorRequests
                .AsNoTracking()                          // للقراءة فقط
                .Include(r => r.Specialization)          // علشان اسم التخصص
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

     
    }
}
