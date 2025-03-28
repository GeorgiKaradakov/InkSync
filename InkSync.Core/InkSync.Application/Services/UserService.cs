using InkSync.Application.DTOs;
using InkSync.Domain.Entities;

namespace InkSync.Application.Services;

public class UserService : IUserService
{
    public async Task<AuthResultDTO> CreateUserAsync(RegisterUserDTO userDTO)
    {
        throw new NotImplementedException();
    }

    public Task DeleteUserAsync(RegisterUserDTO userDTO)
    {
        throw new NotImplementedException();
    }
}
