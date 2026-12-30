using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces;

public interface IVillageRepository
{
    Task<List<Village>> GetByCenterIdAsync(
        int centerId,
        CancellationToken cancellationToken = default);
}