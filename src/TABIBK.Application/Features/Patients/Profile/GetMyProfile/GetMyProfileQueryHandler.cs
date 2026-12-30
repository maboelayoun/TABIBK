using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Patients.Profile.GetMyProfile;

public class GetMyProfileQueryHandler
    : IRequestHandler<GetMyProfileQuery, MyProfileDto?>
{
    private readonly IUserProfileRepository _repository;

    public GetMyProfileQueryHandler(
        IUserProfileRepository repository)
    {
        _repository = repository;
    }

    public async Task<MyProfileDto?> Handle(
        GetMyProfileQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetMyProfileAsync(
            request.UserId,
            cancellationToken);
    }
}