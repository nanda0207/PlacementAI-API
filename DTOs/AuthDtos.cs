using System;

namespace PlacementAI.API.DTOs
{
    public record RegisterDto(string Email, string Password, string FullName, string Role);
    public record LoginDto(string Email, string Password);
    public record AuthResponseDto(string Token, string RefreshToken, string Email, string Role, Guid UserId);
}
