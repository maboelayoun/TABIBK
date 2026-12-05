using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class UserOtpRepository : IUserOtpRepository
{
    private readonly ApplicationDbContext _context;

    public UserOtpRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(UserOtp otp)
    {
        await _context.UserOtps.AddAsync(otp);
    }
    public async Task<UserOtp?> GetActiveOtpAsync(
    int userId,
    string code)
    {
        return await _context.UserOtps
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.Code == code);
    }
    public async Task<UserOtp?>GetLatestOtpAsync(int userId)
    {
       return await _context.UserOtps.Where(x => x.UserId == userId).OrderByDescending(x=>x.CreatedDate).FirstOrDefaultAsync();
       
    }
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}