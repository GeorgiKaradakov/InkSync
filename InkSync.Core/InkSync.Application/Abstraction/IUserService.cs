using InkSync.Application.DTOs;
using InkSync.Domain.Entities;

namespace InkSync.Application.Abstraction;

public interface IUserService
{
    Task<UserDTO?> GetUserByIdAsync(Guid id);
    Task<UserDTO?> GetUserByEmailAsync(string email);
    Task<UserDTO?> UpdateUserInfoAsync(UserDTO user);
    Task<IEnumerable<string>> GetUserEmails(string query);
    Task DeleteUserAsync(Guid id);
}
