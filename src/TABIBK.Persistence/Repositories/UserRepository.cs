using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Common.Exceptions;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;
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
            //this solution temparay untile handle only one email shoulb register
           return await _context.Users.Where(x => x.Email == Email).OrderByDescending(x=>x.Id).FirstOrDefaultAsync();
            //return await _context.Users
            // .FirstOrDefaultAsync(x => x.Email == Email);
        }
        public async Task<List<User>> GetByRoleAsync(UserRole role)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.Role == role)          // لو الـ Role عندك string: u.Role == "Doctor"
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }

        public async Task<bool> ChangePasswordAsync(
    int userId,
    string currentPassword,
    string newPassword,
    CancellationToken cancellationToken = default)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(
                    u => u.Id == userId && u.IsActive,
                    cancellationToken);

            if (user is null)
                return false;

            if (!BCrypt.Net.BCrypt.Verify(
                currentPassword,
                user.PasswordHash))
            {
                throw new BusinessException(
                    "كلمة المرور الحالية غير صحيحة.");
            }

            if (BCrypt.Net.BCrypt.Verify(
                newPassword,
                user.PasswordHash))
            {
                throw new BusinessException(
                    "كلمة المرور الجديدة يجب أن تختلف عن الحالية.");
            }

            user.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(newPassword);

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
