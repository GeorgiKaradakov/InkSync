using InkSync.Application.DTOs;
using InkSync.Domain.Entities;

namespace InkSync.Application.Services;

public interface IUserService
{
    Task<AuthResultDTO> RegisterUser(RegisterUserDTO userDTO);
    Task<AuthResultDTO> LoginUser(LoginUserDTO userDTO);
    Task DeleteUserAsync(RegisterUserDTO userDTO);
}
