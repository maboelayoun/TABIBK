using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async  Task AddAsync(User user)
        {
            await _context.AddAsync(user);
        }

        public async Task<User> GetByPhoneNumberAsync(string phoneNumber)
        {
            return await _context.Users
             .FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
        }
        public async Task<User> GetByEmailAsync(string Email)
        {
            return await _context.Users
             .FirstOrDefaultAsync(x => x.Email == Email);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
