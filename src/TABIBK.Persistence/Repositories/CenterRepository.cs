using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class CenterRepository : ICenterRepository
{
    private readonly ApplicationDbContext _context;

    public CenterRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<District>> GetByGovernorateIdAsync(
        int governorateId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Districts
            .AsNoTracking()
            .Where(x => x.GovernorateId == governorateId)
            .OrderBy(x => x.NameAr)
            .ToListAsync(cancellationToken);
    }
}