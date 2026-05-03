using Ticketing.Domain.Entities;

namespace Ticketing.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateToken(User user);
}
