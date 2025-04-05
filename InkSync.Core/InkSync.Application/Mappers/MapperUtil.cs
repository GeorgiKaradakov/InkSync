using InkSync.Application.DTOs;
using InkSync.Application.Utils;
using InkSync.Domain.Entities;

namespace InkSync.Application.Mappers;

public static class MapperUtil
{
    public static User MapRegisterDtoToUser(RegisterUserDTO user)
    {
        string userName = GenerateUserName(user.FirstName, user.LastName);
        string passHash = PasswordHasher.Hash(user.Password);
        return new User(user.FirstName, user.LastName, userName, user.Email, passHash);
    }

    public static AuthResponseDTO MapToAuthDTO(User user, TokensDTO tokenDTO)
    {
        return new AuthResponseDTO
        {
            AccessToken = tokenDTO.AccessToken,
            RefreshToken = tokenDTO.RefreshToken,
            ExpiresAt = tokenDTO.ExpiresAt,
            UserId = user.ID,
            Email = user.Email,
            UserName = user.UserName,
            Role = user.Role,
        };
    }

    public static UserTokens MapToUserTokens(UserTokensDTO userTokensDTO)
    {
        return new UserTokens(
            userTokensDTO.Id,
            userTokensDTO.UserId,
            userTokensDTO.Token,
            userTokensDTO.ExpiresAt,
            userTokensDTO.IsRevoked,
            userTokensDTO.RevokedAt,
            userTokensDTO.DeviceInfo,
            userTokensDTO.IpAddress
        );
    }

    private static string GenerateUserName(string firstName, string lastName)
    {
        return $"{Char.ToLower(firstName[0])}{lastName.ToLower()}{new Random().Next(100, 100000)}";
    }
}
