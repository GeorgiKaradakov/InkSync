using InkSync.Domain.Entities;

namespace InkSync.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> CreateUserAsync(User user);
    Task<User?> GetUserByIdAsync(Guid id);
    Task<IEnumerable<string>> GetUserEmails(string query);
    Task<User?> GetUserByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task DeleteUserAsync(Guid id);
}
