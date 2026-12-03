using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class UserOtpRepository(ApplicationDbContext context) : IUserOtpRepository
{
    public void Add(UserOtp otp) => context.UserOtps.Add(otp);

    public Task<UserOtp?> GetAsync(int id, CancellationToken cancellationToken) =>
        context.UserOtps.Include(otp => otp.User).ThenInclude(user => user.Patients)
            .FirstOrDefaultAsync(otp => otp.Id == id, cancellationToken);

    public Task<UserOtp?> GetLatestAsync(int userId, OtpPurpose? purpose, CancellationToken cancellationToken) =>
        context.UserOtps.Where(otp => otp.UserId == userId && (purpose == null || otp.Purpose == purpose))
            .OrderByDescending(otp => otp.Id).FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountSinceAsync(int userId, DateTime since, CancellationToken cancellationToken) =>
        context.UserOtps.CountAsync(otp => otp.UserId == userId && otp.CreatedDate >= since, cancellationToken);
}
