using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByPhoneNumberAsync(string phoneNumber);
        Task<User?> GetByEmailAsync(string Email);

        Task AddAsync(User user);

        Task SaveChangesAsync();
    }
}
