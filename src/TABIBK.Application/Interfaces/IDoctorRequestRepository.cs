using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces
{
    public interface IDoctorRequestRepository
    {
        Task AddAsync(DoctorRequest request);

        Task<DoctorRequest?> GetByIdAsync(int id);
        Task<DoctorRequest?> GetByPhoneAsync(string PhoneNumber);
        Task<List<DoctorRequest>> GetPendingAsync();
        Task<DoctorRequest?> GetByIdWithSpecializationAsync(int id);
        Task SaveChangesAsync();
    }
}
