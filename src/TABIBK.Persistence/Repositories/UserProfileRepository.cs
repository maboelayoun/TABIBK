using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Patients.Profile.GetMyProfile;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Enums;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Repositories;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly ApplicationDbContext _context;

    public UserProfileRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MyProfileDto?> GetMyProfileAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId &&
                        u.Role == TABIBK.Domain.Enums.UserRole.Patient)
            .Select(u => new MyProfileDto
            {
                UserId = u.Id,
                FullName = u.FullName,
                PhoneNumber = u.PhoneNumber,
                Email = u.Email,

                DateOfBirth = u.Patients
                    .Where(p => p.IsAccountOwner)
                    .Select(p => p.DateOfBirth)
                    .FirstOrDefault(),

                Gender = u.Patients
                    .Where(p => p.IsAccountOwner)
                    .Select(p => p.Gender)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdateMyProfileAsync(
    int userId,
    string fullName,
    string? email,
    DateTime? dateOfBirth,
    string? gender,
    CancellationToken cancellationToken = default)
    {
        if (userId <= 0 || string.IsNullOrWhiteSpace(fullName))
            throw new InvalidOperationException(
                "يرجى إدخال الاسم بشكل صحيح.");

        fullName = fullName.Trim();
        email = string.IsNullOrWhiteSpace(email)
            ? null
            : email.Trim();

        if (dateOfBirth.HasValue &&
            dateOfBirth.Value.Date > DateTime.Today)
        {
            throw new InvalidOperationException(
                "تاريخ الميلاد لا يمكن أن يكون في المستقبل.");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(
                u => u.Id == userId &&
                     u.Role == UserRole.Patient,
                cancellationToken);

        if (user is null)
            return false;

        var accountOwner = await _context.Patients
            .FirstOrDefaultAsync(
                p => p.UserId == userId &&
                     p.IsAccountOwner,
                cancellationToken);

        user.FullName = fullName;
        user.Email = email;

        if (accountOwner is null)
        {
            accountOwner = new Patient
            {
                UserId = userId,
                FullName = fullName,
                MobileNumber = user.PhoneNumber,
                DateOfBirth = dateOfBirth,
                Gender = gender,
                IsAccountOwner = true
            };

            _context.Patients.Add(accountOwner);
        }
        else
        {
            accountOwner.FullName = fullName;
            accountOwner.DateOfBirth = dateOfBirth;
            accountOwner.Gender = gender;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}