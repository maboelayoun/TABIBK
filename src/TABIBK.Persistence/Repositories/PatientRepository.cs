using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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
        public async Task<List<Patient>> GetByUserIdAsync(
    int userId,
    CancellationToken cancellationToken = default)
        {
            return await _context.Patients
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.IsAccountOwner)
                .ThenBy(p => p.FullName)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(
    Patient patient,
    CancellationToken cancellationToken = default)
        {
            await _context.Patients.AddAsync(
                patient,
                cancellationToken);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
