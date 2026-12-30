using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces;

public interface IGovernorateRepository
{
    Task<List<Governorate>> GetAllAsync(
        CancellationToken cancellationToken = default);
}