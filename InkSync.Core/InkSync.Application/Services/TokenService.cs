using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace InkSync.Application.Services;

public class TokenService : ITokenService
{
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;
    private readonly string _jwtSecret;
    private readonly int _jwtLifeTime;

    private IUserRepository _userRepo;
    private ITokenRepository _tokenRepo;

    public TokenService(
        string issuer,
        string audience,
        string secret,
        int lifeTime,
        IUserRepository userRepo,
        ITokenRepository tokenRepo
    )
    {
        _jwtIssuer = issuer;
        _jwtAudience = audience;
        _jwtSecret = secret;
        _jwtLifeTime = lifeTime;

        _userRepo = userRepo;
        _tokenRepo = tokenRepo;
    }

    public string GenerateJwtToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.ID.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, "User"),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

        var token = new JwtSecurityToken(
            issuer: _jwtIssuer,
            audience: _jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtLifeTime),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using (var ran = RandomNumberGenerator.Create())
        {
            ran.GetBytes(randomBytes);
        }

        return Convert.ToBase64String(randomBytes);
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret)),
            ValidateLifetime = false,
        };

        var tokenHandler = new JwtSecurityTokenHandler();

        try
        {
            var principal = tokenHandler.ValidateToken(
                token,
                tokenValidationParameters,
                out SecurityToken validatedToken
            );

            if (
                validatedToken is JwtSecurityToken jwtSecurityToken
                && jwtSecurityToken.Header.Alg.Equals(
                    SecurityAlgorithms.HmacSha256,
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return principal;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<AuthResultDTO> RefreshTokensAsync(string refreshToken)
    {
        if (await _tokenRepo.IsRefreshTokenValid(refreshToken))
            throw new ArgumentException("Invalid or expired refresh token!");

        var token = await _tokenRepo.GetRefreshTokenAsync(refreshToken);
        var user = await _userRepo.GetUserByIdAsync(token.UserId);
        if (user is null)
            throw new ArgumentException("User not found!");

        var newJwt = GenerateJwtToken(user);
        var newRefresh = GenerateRefreshToken();

        await _tokenRepo.UpdateRefreshToken(refreshToken, newRefresh, DateTime.UtcNow.AddDays(7));

        return new AuthResultDTO
        {
            AccessToken = newJwt,
            RefreshToken = newRefresh,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtLifeTime),

            UserId = user.ID,
            Email = user.Email,
            UserName = user.UserName,
            Role = "User",
        };
    }
}
