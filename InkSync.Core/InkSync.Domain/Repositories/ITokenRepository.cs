using InkSync.Domain.Entities;

namespace InkSync.Domain.Repositories;

public interface ITokenRepository
{
    Task<string?> SaveRefreshTokenAsync(UserTokens refreshToken);
    Task RevokeRefreshTokenAsync(string token);
    Task<bool> IsRefreshTokenValid(string token);
    Task<UserTokens?> GetRefreshTokenAsync(string token);
    Task UpdateRefreshToken(string oldToken, string token, DateTime expiresAt);
}
