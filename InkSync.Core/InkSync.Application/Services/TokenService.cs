using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Application.Mappers;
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

    public TokenService(IUserRepository userRepo, ITokenRepository tokenRepo)
    {
        _jwtIssuer = Environment.GetEnvironmentVariable("Issuer");
        _jwtAudience = Environment.GetEnvironmentVariable("Audience");
        _jwtSecret = Environment.GetEnvironmentVariable("SecretKey");
        _jwtLifeTime = Convert.ToInt32(Environment.GetEnvironmentVariable("LifeTime"));

        _userRepo = userRepo;
        _tokenRepo = tokenRepo;
    }

    public async Task SaveRefreshToken(UserTokensDTO tokensDTO)
    {
        await _tokenRepo.SaveRefreshTokenAsync(MapperUtil.MapToUserTokens(tokensDTO));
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

    public string GenerateJwtToken(ClaimsPrincipal claim)
    {
        var userId = claim.FindFirst(JwtRegisteredClaimNames.Sub).ToString();
        var email = claim.FindFirst(JwtRegisteredClaimNames.Email).ToString();
        var userName = claim.FindFirst(ClaimTypes.Name).ToString();

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Name, userName),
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

    public RefreshTokenDTO GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using (var ran = RandomNumberGenerator.Create())
        {
            ran.GetBytes(randomBytes);
        }

        return new RefreshTokenDTO
        {
            RefreshToken = Convert.ToBase64String(randomBytes),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
        };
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
                    SecurityAlgorithms.HmacSha512,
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

    public ClaimsPrincipal? ValidateJwt(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSecret);

            var parameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),

                ValidateIssuer = true,
                ValidIssuer = _jwtIssuer,

                ValidateAudience = true,
                ValidAudience = _jwtAudience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
            };

            var principal = tokenHandler.ValidateToken(token, parameters, out var validatedToken);

            if (
                validatedToken is JwtSecurityToken jwt
                && jwt.Header.Alg.Equals(
                    SecurityAlgorithms.HmacSha512,
                    StringComparison.InvariantCultureIgnoreCase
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

    public async Task<AuthResponseDTO> RefreshTokensAsync(string refreshToken)
    {
        if (!(await _tokenRepo.IsRefreshTokenValid(refreshToken)))
            throw new ArgumentException("Invalid or expired refresh token!");

        var token = await _tokenRepo.GetRefreshTokenAsync(refreshToken);
        var user = await _userRepo.GetUserByIdAsync(token.UserId);
        if (user is null)
            throw new ArgumentException("User not found!");

        var newJwt = GenerateJwtToken(user);
        var newRefresh = GenerateRefreshToken();

        await _tokenRepo.UpdateRefreshToken(
            refreshToken,
            newRefresh.RefreshToken,
            newRefresh.ExpiresAt
        );

        return new AuthResponseDTO
        {
            AccessToken = newJwt,
            RefreshToken = newRefresh.RefreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtLifeTime),

            UserId = user.ID,
            Email = user.Email,
            UserName = user.UserName,
            Role = "User",
        };
    }
}
