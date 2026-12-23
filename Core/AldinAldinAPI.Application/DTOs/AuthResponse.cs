namespace AldinAldinAPI.Application.DTOs;

public record AuthResponse(string Token, DateTime Expiration, string RefreshToken, UserDto User);
