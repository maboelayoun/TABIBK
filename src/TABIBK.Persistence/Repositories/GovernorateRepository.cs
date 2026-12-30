using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class GovernorateRepository : IGovernorateRepository
{
    private readonly ApplicationDbContext _context;

    public GovernorateRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Governorate>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Governorates
            .AsNoTracking()
            .OrderBy(x => x.NameAr)
            .ToListAsync(cancellationToken);
    }
}