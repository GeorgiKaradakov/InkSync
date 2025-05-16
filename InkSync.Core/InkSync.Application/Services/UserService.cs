using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Application.Mappers;
using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;

namespace InkSync.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;

    public UserService(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public Task DeleteUserAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<UserDTO?> GetUserByEmailAsync(string email)
    {
        var user = await _userRepo.GetUserByEmailAsync(email);
        return user is null ? null : MapperUtil.MapToUserDTO(user);
    }

    public async Task<UserDTO?> GetUserByIdAsync(Guid id)
    {
        var user = await _userRepo.GetUserByIdAsync(id);
        return user is null ? null : MapperUtil.MapToUserDTO(user);
    }

    public async Task<IEnumerable<string>> GetUserEmails(string query)
    {
        if (query.Length == 0)
            return Enumerable.Empty<string>();

        return await _userRepo.GetUserEmails(query);
    }

    public Task<UserDTO?> UpdateUserInfoAsync(UserDTO user)
    {
        throw new NotImplementedException();
    }
}
