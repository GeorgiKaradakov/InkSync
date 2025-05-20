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

    public static UserDTO MapToUserDTO(User user)
    {
        return new UserDTO
        {
            ID = user.ID,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserName = user.UserName,
            Email = user.Email,
            BirthDay = user.BirthDay,
            Description = user.Description,
            ImageUrl = user.ImageUrl,
            Role = user.Role,
        };
    }

    public static User MapToUser(UserDTO user)
    {
        return new User(
            user.ID,
            user.FirstName,
            user.LastName,
            user.UserName,
            user.Email,
            user.BirthDay,
            user.Description,
            user.ImageUrl,
            user.Role
        );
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

    public static Whiteboard MapToWhiteboard(WhiteboardDTO dto)
    {
        return new Whiteboard(dto.WhiteboardID, dto.Name, dto.ImageURL, dto.IsTrashed);
    }

    public static WhiteboardDTO MapToWhiteboardDTO(Whiteboard wb, Guid userID)
    {
        return new WhiteboardDTO
        {
            UserID = userID,
            WhiteboardID = wb.ID,
            Name = wb.Name,
            ImageURL = wb.ImageURL,
            IsTrashed = wb.IsTrashed,
        };
    }

    public static Invite MapToInvite(DTOs.InviteDTO dto)
    {
        return new Invite(dto.ID, dto.InviterID, null, dto.Role, dto.WhiteboardID);
    }

    public static InviteDTO MapToInviteDTO(Invite invite, string? inviterEmail = null)
    {
        return new InviteDTO
        {
            ID = invite.ID,
            InviterID = invite.InviterID,
            Role = invite.Role,
            WhiteboardID = invite.WhiteboardID,
            InviterEmail = inviterEmail,
        };
    }

    public static Notification MapToNotification(NotificationDTO dto)
    {
        return new Notification(
            dto.ID,
            dto.ReceiverID,
            dto.Message,
            dto.SendAt,
            dto.IsRead,
            dto.IsInvite,
            dto.InviteID
        );
    }

    public static NotificationDTO MapToNotificationDTO(Notification notif)
    {
        return new NotificationDTO
        {
            ID = notif.ID,
            ReceiverID = notif.ReceiverID,
            Message = notif.Message,
            SendAt = notif.SendAt,
            IsRead = notif.IsRead,
            IsInvite = notif.IsInvite,
            InviteID = notif.InviteID,
        };
    }

    private static string GenerateUserName(string firstName, string lastName)
    {
        return $"{Char.ToLower(firstName[0])}{lastName.ToLower()}{new Random().Next(100, 100000)}";
    }
}
