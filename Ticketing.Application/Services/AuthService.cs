using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Common;
using Ticketing.Application.DTOs;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Services;

public sealed class AuthService(ITicketingDbContext db, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
{
    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
        {
            return Result<AuthResponse>.Fail("Email and an 8+ character password are required.");
        }

        if (await db.Users.AnyAsync(x => x.Email == email, cancellationToken))
        {
            return Result<AuthResponse>.Fail("Email is already registered.");
        }

        var user = new User
        {
            Email = email,
            FullName = request.FullName.Trim(),
            PasswordHash = passwordHasher.Hash(request.Password)
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return Result<AuthResponse>.Ok(ToAuthResponse(user));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email, cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result<AuthResponse>.Fail("Invalid credentials.");
        }

        return Result<AuthResponse>.Ok(ToAuthResponse(user));
    }

    private AuthResponse ToAuthResponse(User user) => new(user.Id, user.Email, user.FullName, jwtTokenService.CreateToken(user));

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
