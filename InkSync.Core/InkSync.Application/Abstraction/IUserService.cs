using InkSync.Application.DTOs;
using InkSync.Domain.Entities;

namespace InkSync.Application.Services;

public interface IUserService
{
    Task<AuthResultDTO> CreateUserAsync(RegisterUserDTO userDTO);
    Task DeleteUserAsync(RegisterUserDTO userDTO);
}
