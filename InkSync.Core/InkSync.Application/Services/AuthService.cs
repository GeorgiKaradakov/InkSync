using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Application.Mappers;
using InkSync.Application.Utils;
using InkSync.Domain.Repositories;
using Microsoft.AspNetCore.Http;

namespace InkSync.Application.Services;

public class AuthService : IAuthService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    private readonly IUserRepository _repo;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository _repo,
        ITokenService _tokenService,
        IHttpContextAccessor _httpContextAccessor
    )
    {
        this._httpContextAccessor = _httpContextAccessor;

        this._repo = _repo;
        this._tokenService = _tokenService;
    }

    public async Task<AuthResponseDTO> LoginUser(LoginUserDTO userDTO)
    {
        try
        {
            var user = await _repo.GetUserByEmailAsync(userDTO.Email);

            if (user is null || !PasswordHasher.verify(userDTO.Password, user.PassHash))
                throw new ArgumentException("Invalid email or password!");

            var context = _httpContextAccessor.HttpContext;

            string ipAddress = context?.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            var refreshToken = _tokenService.GenerateRefreshToken();
            await _tokenService.SaveRefreshToken(
                new UserTokensDTO
                {
                    Id = Guid.NewGuid(),
                    UserId = user.ID,
                    Token = refreshToken.RefreshToken,
                    ExpiresAt = refreshToken.ExpiresAt,
                    IsRevoked = false,
                    IpAddress = ipAddress,
                }
            );

            return MapperUtil.MapToAuthDTO(
                user,
                new TokensDTO
                {
                    AccessToken = _tokenService.GenerateJwtToken(user),
                    RefreshToken = refreshToken.RefreshToken,
                    ExpiresAt = refreshToken.ExpiresAt,
                }
            );
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task<AuthResponseDTO> RegisterUser(RegisterUserDTO userDTO)
    {
        try
        {
            if (await _repo.EmailExistsAsync(userDTO.Email))
            {
                throw new ArgumentException("User with this email already exists!");
            }

            var user = await _repo.CreateUserAsync(MapperUtil.MapRegisterDtoToUser(userDTO));

            if (user is null)
                throw new ArgumentException("Something went wrong on our part. Please try again!");

            var context = _httpContextAccessor.HttpContext;

            string ipAddress = context?.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            var refreshToken = _tokenService.GenerateRefreshToken();
            await _tokenService.SaveRefreshToken(
                new UserTokensDTO
                {
                    Id = Guid.NewGuid(),
                    UserId = user.ID,
                    Token = refreshToken.RefreshToken,
                    ExpiresAt = refreshToken.ExpiresAt,
                    IsRevoked = false,
                    IpAddress = ipAddress,
                }
            );

            return MapperUtil.MapToAuthDTO(
                user,
                new TokensDTO
                {
                    AccessToken = _tokenService.GenerateJwtToken(user),
                    RefreshToken = refreshToken.RefreshToken,
                    ExpiresAt = refreshToken.ExpiresAt,
                }
            );
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public Task DeleteUserAsync(RegisterUserDTO userDTO)
    {
        throw new NotImplementedException();
    }
}
