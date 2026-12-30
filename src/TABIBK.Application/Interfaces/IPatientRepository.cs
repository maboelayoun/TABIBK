using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TABIBK.Application.Interfaces
{
    public interface IPatientRepository
    {
            Task<List<Patient>> GetAllWithUserAsync();
            Task<Patient?> GetByIdWithUserAsync(int id);
        Task<List<Patient>> GetByUserIdAsync(
      int userId,
      CancellationToken cancellationToken = default);

        Task AddAsync(
            Patient patient,
            CancellationToken cancellationToken = default);
        Task SaveChangesAsync();
    }
}
