using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByPhoneNumberAsync(string phoneNumber);
        Task<User?> GetByEmailAsync(string Email);
        Task<List<User>> GetByRoleAsync(UserRole role);

        Task AddAsync(User user);
        Task<bool> ChangePasswordAsync(
    int userId,
    string currentPassword,
    string newPassword,
    CancellationToken cancellationToken = default);
        Task SaveChangesAsync();
    }
}
