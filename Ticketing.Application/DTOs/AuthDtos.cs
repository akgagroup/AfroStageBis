namespace Ticketing.Application.DTOs;

public sealed record RegisterRequest(string Email, string FullName, string Password);
public sealed record LoginRequest(string Email, string Password);
public sealed record AuthResponse(Guid UserId, string Email, string FullName, string Token);
public sealed record UserResponse(Guid Id, string Email, string FullName);
