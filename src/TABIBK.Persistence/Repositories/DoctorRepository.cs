using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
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
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
