using System.Threading;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByPhoneNumberAsync(string normalizedPhone, CancellationToken cancellationToken);
    Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken);
    Task<User?> GetLegacyByEmailAsync(string normalizedEmail, CancellationToken cancellationToken);
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);
    void Add(User user);
    Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken);
}
