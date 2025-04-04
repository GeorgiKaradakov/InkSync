using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Application.Mappers;
using InkSync.Application.Utils;
using InkSync.Domain.Repositories;

namespace InkSync.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repo;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository _repo, ITokenService _tokenService)
    {
        this._repo = _repo;
        this._tokenService = _tokenService;
    }

    public async Task<AuthResponseDTO> LoginUser(LoginUserDTO userDTO)
    {
        try
        {
            var user = await _repo.GetUserByEmailAsync(userDTO.Email);

            if (user is null || !PasswordHasher.verify(userDTO.Password, user.PassHash))
                throw new ArgumentException("Wrong email or password!");

            var refreshToken = _tokenService.GenerateRefreshToken();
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
            var user = await _repo.CreateUserAsync(MapperUtil.MapRegisterDtoToUser(userDTO));

            if (user is null)
                throw new ArgumentException("Something went wrong on our part. Please try again!");

            var refreshToken = _tokenService.GenerateRefreshToken();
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
