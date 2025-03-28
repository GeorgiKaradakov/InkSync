using InkSync.Application.DTOs;
using InkSync.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace InkSync.Application.Mappers;

public static class MapperUtil
{
    private static readonly PasswordHasher<object> _passwordHasher = new();

    public static User MapRegisterDtoToUser(RegisterUserDTO user)
    {
        string userName = GenerateUserName(user.FirstName, user.LastName);
        string passHash = _passwordHasher.HashPassword(null, user.Password);
        return new User(user.FirstName, user.LastName, userName, user.Email, passHash);
    }

    public static AuthResultDTO MapUserToAuthDTO(User user)
    {
        return new AuthResultDTO { UserID = user.ID, Email = user.Email };
    }

    private static string GenerateUserName(string firstName, string lastName)
    {
        return $"{Char.ToLower(firstName[0])}${lastName.ToLower()}${new Random().Next(100, 100000)}";
    }
}
