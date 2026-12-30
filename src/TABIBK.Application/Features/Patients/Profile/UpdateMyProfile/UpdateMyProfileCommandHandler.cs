using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Patients.Profile.UpdateMyProfile;

public class UpdateMyProfileCommandHandler
    : IRequestHandler<UpdateMyProfileCommand, bool>
{
    private readonly IUserProfileRepository _repository;

    public UpdateMyProfileCommandHandler(
        IUserProfileRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        UpdateMyProfileCommand request,
        CancellationToken cancellationToken)
    {
        return await _repository.UpdateMyProfileAsync(
            request.UserId,
            request.FullName,
            request.Email,
            request.DateOfBirth,
            request.Gender,
            cancellationToken);
    }
}