using MediatR;

namespace TABIBK.Application.Features.Authentication.RegisterUser;

public record RegisterUserCommand(
    string FullName,
    string PhoneNumber,
    string Password,
    string? Email
) : IRequest<AccountResult>;
