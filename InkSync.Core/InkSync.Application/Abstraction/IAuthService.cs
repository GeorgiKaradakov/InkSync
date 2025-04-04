using InkSync.Application.DTOs;
using InkSync.Domain.Entities;

namespace InkSync.Application.Services;

public interface IAuthService
{
    Task<AuthResponseDTO> RegisterUser(RegisterUserDTO userDTO);
    Task<AuthResponseDTO> LoginUser(LoginUserDTO userDTO);
    Task DeleteUserAsync(RegisterUserDTO userDTO);
}
