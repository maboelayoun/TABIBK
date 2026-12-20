using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces
{
    public  interface IDoctorRepository
    {
        Task AddAsync(Doctor doctor);
        Task<Doctor?> GetByIdAsync(int id);
        Task<List<Doctor>> GetAllWithDetailsAsync();
        Task<Doctor?> GetByIdWithUserAsync(int id);
        Task SaveChangesAsync();
    }
}
