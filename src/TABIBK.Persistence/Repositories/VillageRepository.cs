using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class VillageRepository : IVillageRepository
{
    private readonly ApplicationDbContext _context;

    public VillageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Village>> GetByCenterIdAsync(
        int centerId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Villages
            .AsNoTracking()
            .Where(x => x.DistrictId == centerId)
            .OrderBy(x => x.NameAr)
            .ToListAsync(cancellationToken);
    }
}