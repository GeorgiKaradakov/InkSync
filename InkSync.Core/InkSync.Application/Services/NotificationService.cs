using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Application.Mappers;
using InkSync.Domain.Repositories;

namespace InkSync.Application.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notifRepo;

    public NotificationService(INotificationRepository notifRepo)
    {
        this._notifRepo = notifRepo;
    }

    public async Task<NotificationDTO> CreateNotification(NotificationDTO notif)
    {
        var notification = await _notifRepo.CreateNotifications(
            MapperUtil.MapToNotification(notif)
        );
        return MapperUtil.MapToNotificationDTO(notification);
    }

    public async Task ClearNotification(Guid NotificationID)
    {
        if (!(await _notifRepo.DeleteNotification(NotificationID)))
            throw new ArgumentException("Something went wrond while clearing the notification.");
    }

    public async Task<IEnumerable<NotificationDTO>> GetNotificationsForUser(Guid UserID)
    {
        var all = (List<Notification>)await _notifRepo.GetNotificationsForUser(UserID);

        return all.Select(o => MapperUtil.MapToNotificationDTO(o));
    }

    public async Task MarkAllAsRead(Guid UserID)
    {
        if (!(await _notifRepo.DeleteNotificationsForUser(UserID)))
            throw new ArgumentException("Something went wrong when clearing the notifications!");
    }
}
