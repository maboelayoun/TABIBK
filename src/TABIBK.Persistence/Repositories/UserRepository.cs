using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public void Add(User user) => context.Users.Add(user);

    public Task<User?> GetByPhoneNumberAsync(string normalizedPhone, CancellationToken cancellationToken) =>
        context.Users.FirstOrDefaultAsync(user => user.NormalizedPhoneNumber == normalizedPhone, cancellationToken);

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken) =>
        context.Users.FirstOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);

    public async Task<User?> GetLegacyByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        var matches = await context.Users
            .Where(user => user.IsActive && user.IsVerified && !user.IsPhoneVerified &&
                user.NormalizedEmail == null && user.Email != null && user.Email.Trim().ToLower() == normalizedEmail)
            .OrderBy(user => user.Id).Take(2).ToListAsync(cancellationToken);
        return matches.Count == 1 ? matches[0] : null;
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        context.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public async Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            context.ChangeTracker.Clear();
            return false;
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            context.ChangeTracker.Clear();
            return false;
        }
    }
}
