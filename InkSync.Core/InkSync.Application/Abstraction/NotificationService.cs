using InkSync.Application.DTOs;

namespace InkSync.Application.Abstraction;

public interface INotificationService
{
    Task MarkAllAsRead(Guid UserID);
    Task ClearNotification(Guid NotificationID);
    Task<IEnumerable<NotificationDTO>> GetNotificationsForUser(Guid UserDTO);
    Task<NotificationDTO> CreateNotification(NotificationDTO notif);
}
