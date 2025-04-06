using System.Security.Claims;
using InkSync.Application.DTOs;
using InkSync.Domain.Entities;

namespace InkSync.Application.Abstraction;

public interface ITokenService
{
    Task SaveRefreshToken(UserTokensDTO tokensDTO);
    string GenerateJwtToken(User user);
    string GenerateJwtToken(ClaimsPrincipal claim);
    RefreshTokenDTO GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    ClaimsPrincipal? ValidateJwt(string token);
    Task<TokensDTO> RefreshTokensAsync(string refreshToken, string accessToken);
}
