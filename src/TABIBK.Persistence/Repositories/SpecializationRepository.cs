using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class SpecializationRepository
    : ISpecializationRepository
{
    private readonly ApplicationDbContext _context;

    public SpecializationRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Specialization>> GetAllAsync()
    {
        return await _context.Specializations
            .Where(x => x.IsActive)
            .ToListAsync();
    }

    public async Task<Specialization?> GetByIdAsync(int id)
    {
        return await _context.Specializations
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> ExistsAsync(string nameAr)
    {
        return await _context.Specializations
            .AnyAsync(x => x.NameAr == nameAr);
    }

    public async Task AddAsync(
        Specialization specialization)
    {
        await _context.Specializations
            .AddAsync(specialization);
    }

    public void Update(
        Specialization specialization)
    {
        _context.Specializations
            .Update(specialization);
    }

    public void Delete(
        Specialization specialization)
    {
        _context.Specializations
            .Remove(specialization);
    }

    public async Task SaveChangesAsync()
    {
        var entries = _context.ChangeTracker.Entries();

        foreach (var entry in entries)
        {
            Console.WriteLine(
                $"{entry.Entity.GetType().Name} - {entry.State}");
        }
        await _context.SaveChangesAsync();
    }
}
