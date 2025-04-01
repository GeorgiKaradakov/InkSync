using System.Security.Claims;
using InkSync.Application.DTOs;
using InkSync.Domain.Entities;

namespace InkSync.Application.Abstraction;

public interface ITokenService
{
    string GenerateJwtToken(User user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    Task<AuthResultDTO> RefreshTokensAsync(string refreshToken);
}
