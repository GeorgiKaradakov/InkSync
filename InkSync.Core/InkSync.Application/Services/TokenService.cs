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
        _jwtIssuer = Environment.GetEnvironmentVariable("Issuer")!;
        _jwtAudience = Environment.GetEnvironmentVariable("Audience")!;
        _jwtSecret = Environment.GetEnvironmentVariable("SecretKey")!;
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
        var userId = claim.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = claim.FindFirst(ClaimTypes.Email)?.Value;
        var userName = claim.Identity?.Name;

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

    private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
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

    public async Task<TokensDTO> RefreshTokensAsync(string refreshToken, string accessToken)
    {
        if (!(await _tokenRepo.IsRefreshTokenValid(refreshToken)))
            throw new ArgumentException("Invalid or expired refresh token!");

        var token = await _tokenRepo.GetRefreshTokenAsync(refreshToken);
        var claims = GetPrincipalFromExpiredToken(accessToken);

        var newJwt = GenerateJwtToken(claims);
        var newRefresh = GenerateRefreshToken();

        await _tokenRepo.UpdateRefreshToken(refreshToken, newRefresh.RefreshToken);

        return new TokensDTO
        {
            AccessToken = newJwt,
            RefreshToken = newRefresh.RefreshToken,
            ExpiresAt = token.ExpiresAt,
        };
    }

    private string GetUserInfoFromClaim(string validAccessToken, string userProperty)
    {
        var claims = ValidateJwt(validAccessToken);

        if (claims is null)
            throw new ArgumentException("invalid token");

        switch (userProperty.ToLower())
        {
            case "email":
                return claims.FindFirst(ClaimTypes.Email)!.Value;

            case "username":
                return claims.FindFirst(ClaimTypes.Name)!.Value;

            case "id":
                return claims.FindFirst(ClaimTypes.NameIdentifier)!.Value;

            case "role":
                return claims.FindFirst(ClaimTypes.Role)!.Value;

            default:
                return "";
        }
    }

    public Dictionary<string, string> GetUserInfoFromClaim(
        string validAccessToken,
        IEnumerable<string> userProperties
    )
    {
        try
        {
            Dictionary<string, string> res = new();

            foreach (var property in userProperties)
            {
                if (res.ContainsKey(property))
                    continue;

                res.Add(property, GetUserInfoFromClaim(validAccessToken, property));
            }

            return res;
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
