using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces;

public interface ICenterRepository
{
    Task<List<District>> GetByGovernorateIdAsync(
        int governorateId,
        CancellationToken cancellationToken = default);
}