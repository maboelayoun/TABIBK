using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly ApplicationDbContext _context;

        public PatientRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Patient>> GetAllWithUserAsync()
        {
            return await _context.Patients
                .AsNoTracking()
                .Include(p => p.User)
                .OrderBy(p => p.User.FullName)
                .ToListAsync();
        }

        public async Task<Patient?> GetByIdWithUserAsync(int id)
        {
            return await _context.Patients
                .Include(p => p.User)                         // من غير AsNoTracking
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
