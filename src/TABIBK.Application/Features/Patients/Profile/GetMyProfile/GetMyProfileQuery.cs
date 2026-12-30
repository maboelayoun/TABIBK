using MediatR;

namespace TABIBK.Application.Features.Patients.Profile.GetMyProfile;

public record GetMyProfileQuery(int UserId)
    : IRequest<MyProfileDto?>;