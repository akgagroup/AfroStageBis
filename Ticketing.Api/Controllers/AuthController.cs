using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticketing.Application.DTOs;
using Ticketing.Application.Services;
using Ticketing.Infrastructure.Persistence;

namespace Ticketing.Api.Controllers;

[Route("api")]
public sealed class AuthController(AuthService authService, TicketingDbContext db) : ApiControllerBase
{
    [HttpPost("auth/register")]
    [AllowAnonymous]
    public async Task<ActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await authService.RegisterAsync(request, cancellationToken));
    }

    [HttpPost("auth/login")]
    [AllowAnonymous]
    public async Task<ActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await authService.LoginAsync(request, cancellationToken));
    }

    [HttpGet("users/me")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> Me(CancellationToken cancellationToken)
    {
        var user = await db.Users.Where(x => x.Id == CurrentUserId)
            .Select(x => new UserResponse(x.Id, x.Email, x.FullName))
            .SingleAsync(cancellationToken);
        return Ok(user);
    }
}
