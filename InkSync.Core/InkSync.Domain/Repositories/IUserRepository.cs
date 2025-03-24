using InkSync.Domain.Entities;

namespace InkSync.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> CreateUserAsync(User user);
    Task<User?> GetUserByIdAsync(Guid id);
    Task<User?> GetUserByEmailAsync(string email);
    Task<User?> GetUserByUserNameAsync(string userName);
    Task DeletedUserAsync(Guid id);
}
