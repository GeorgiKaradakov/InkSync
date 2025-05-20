namespace InkSync.Domain.Repositories;

public interface INotificationRepository
{
    Task<Notification> CreateNotifications(Notification notif);
    Task<IEnumerable<Notification>> GetNotificationsForUser(Guid UserID);
    Task<bool> DeleteNotification(Guid notificationID);
    public Task<bool> DeleteNotificationByInviteId(Guid inviteId);
    Task<bool> DeleteNotificationsForUser(Guid UserID);
}
