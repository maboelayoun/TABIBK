using TABIBK.Domain.Entities;

namespace TABIBK.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}