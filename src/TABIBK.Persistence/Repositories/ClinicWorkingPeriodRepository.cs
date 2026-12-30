using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;
using TABIBK.Persistence.Context;

public class ClinicWorkingPeriodRepository
    : IClinicWorkingPeriodRepository
{
    private readonly ApplicationDbContext _context;

    public ClinicWorkingPeriodRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasOverlapAsync(
     int clinicId,
     DayOfWeek dayOfWeek,
     TimeOnly startTime,
     TimeOnly endTime,
     int? excludePeriodId = null,
     CancellationToken cancellationToken = default)
    {
        return await _context.ClinicWorkingPeriods
            .AnyAsync(x =>
                x.ClinicId == clinicId &&
                x.DayOfWeek == dayOfWeek &&
                x.IsActive &&
                (!excludePeriodId.HasValue ||
                 x.Id != excludePeriodId.Value) &&
                startTime < x.EndTime &&
                endTime > x.StartTime,
                cancellationToken);
    }

    public async Task<int> AddAsync(
        ClinicWorkingPeriod period,
        CancellationToken cancellationToken = default)
    {
        await _context.ClinicWorkingPeriods
            .AddAsync(period, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return period.Id;
    }

    public async Task<List<ClinicWorkingPeriod>> GetByClinicIdAsync(
    int clinicId,
    CancellationToken cancellationToken = default)
    {
        return await _context.ClinicWorkingPeriods
            .AsNoTracking()
            .Where(x =>
                x.ClinicId == clinicId &&
                x.IsActive)
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToListAsync(cancellationToken);
    }
    public async Task<ClinicWorkingPeriod?> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        return await _context.ClinicWorkingPeriods
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }
    public async Task UpdateAsync(
    ClinicWorkingPeriod period,
    CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

}