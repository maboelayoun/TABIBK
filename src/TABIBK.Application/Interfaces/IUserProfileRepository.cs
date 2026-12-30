using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Patients.Profile.GetMyProfile;

namespace TABIBK.Application.Interfaces;

public interface IUserProfileRepository
{
    Task<MyProfileDto?> GetMyProfileAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateMyProfileAsync(
    int userId,
    string fullName,
    string? email,
    DateTime? dateOfBirth,
    string? gender,
    CancellationToken cancellationToken = default);

}