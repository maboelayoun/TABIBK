using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Interfaces;

public interface IUserOtpRepository
{
    void Add(UserOtp otp);
    Task<UserOtp?> GetAsync(int id, CancellationToken cancellationToken);
    Task<UserOtp?> GetLatestAsync(int userId, OtpPurpose? purpose, CancellationToken cancellationToken);
    Task<int> CountSinceAsync(int userId, DateTime since, CancellationToken cancellationToken);
}
