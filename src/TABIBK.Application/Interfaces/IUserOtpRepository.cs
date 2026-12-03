using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces;

public interface IUserOtpRepository
{
    Task AddAsync(UserOtp otp);

    Task<UserOtp?> GetActiveOtpAsync(
        int userId,
        string code);
    Task<UserOtp?>GetLatestOtpAsync(int userId);
    Task SaveChangesAsync();
}