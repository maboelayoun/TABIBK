using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Doctors.SearchDoctors;
using TABIBK.Domain.Entities;
using TABIBK.Models.Common;

namespace TABIBK.Application.Interfaces
{
    public  interface IDoctorRepository
    {
        Task AddAsync(Doctor doctor);
        Task<Doctor?> GetByIdAsync(int id);
        Task<List<Doctor>> GetAllWithDetailsAsync();
        Task<Doctor?> GetByIdWithUserAsync(int id);
        Task<Doctor?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<PagedResult<DoctorSearchResultDto>> SearchAsync(
        SearchDoctorsQuery request,
        CancellationToken cancellationToken = default);

        Task SaveChangesAsync();
    }
}
