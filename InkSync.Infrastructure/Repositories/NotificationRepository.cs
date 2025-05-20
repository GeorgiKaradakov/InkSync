using System.Data;
using InkSync.Domain.Repositories;
using InkSync.Infrastructure.DB;

namespace InkSync.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    public async Task<Notification> CreateNotifications(Notification notif)
    {
        using var conn = DBContext.GetConnection();

        const string query =
            @"
        INSERT INTO Notifications (ID, ReceiverID, Message, SendAt, IsRead, IsInvite, InviteID)
        VALUES (@ID, @ReceiverID, @Message, @SendAt, @IsRead, @IsInvite, @InviteID)
    ";

        using var cmd = DBContext.CreateCommand(
            query,
            conn,
            new Dictionary<string, object>
            {
                { "@ID", notif.ID },
                { "@ReceiverID", notif.ReceiverID },
                { "@Message", notif.Message },
                { "@SendAt", notif.SendAt },
                { "@IsRead", notif.IsRead },
                { "@IsInvite", notif.IsInvite },
                { "@InviteID", notif.IsInvite ? notif.InviteID : DBNull.Value },
            }
        );

        try
        {
            if (conn.State != System.Data.ConnectionState.Open)
                await conn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();

            return notif;
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"[CreateNotifications] Failed: {ex.Message}");
        }
    }

    public async Task<bool> DeleteNotification(Guid notificationID)
    {
        using var conn = DBContext.GetConnection();
        var sql = "DELETE FROM Notifications WHERE ID = @ID";
        using var cmd = DBContext.CreateCommand(sql, conn, new() { { "@ID", notificationID } });

        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync();

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteNotificationByInviteId(Guid inviteId)
    {
        using var conn = DBContext.GetConnection();
        string query = "DELETE FROM Notifications WHERE InviteID = @InviteID";

        using var cmd = DBContext.CreateCommand(query, conn, new() { { "@InviteID", inviteId } });

        try
        {
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync();

            int affected = await cmd.ExecuteNonQueryAsync();
            return affected > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("[DeleteNotificationByInviteId] Error: " + ex.Message);
            return false;
        }
    }

    public async Task<bool> DeleteNotificationsForUser(Guid userID)
    {
        using var conn = DBContext.GetConnection();
        var sql = "DELETE FROM Notifications WHERE ReceiverID = @ReceiverID AND IsInvite = 0;";
        using var cmd = DBContext.CreateCommand(sql, conn, new() { { "@ReceiverID", userID } });

        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync();

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<Notification> GetNotification(Guid notificationID)
    {
        using var conn = DBContext.GetConnection();
        var sql = "SELECT * FROM Notifications WHERE ID = @ID";
        using var cmd = DBContext.CreateCommand(sql, conn, new() { { "@ID", notificationID } });

        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync();

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Notification(
                reader.GetGuid(0),
                reader.GetGuid(1),
                reader.GetString(2),
                reader.GetDateTime(3),
                reader.GetBoolean(4),
                reader.GetBoolean(5),
                reader.IsDBNull(6) ? (Guid?)null : reader.GetGuid(6)
            );
        }

        throw new ArgumentException("Notification not found.");
    }

    public async Task<IEnumerable<Notification>> GetNotificationsForUser(Guid userID)
    {
        List<Notification> notifications = new();

        using var conn = DBContext.GetConnection();
        var sql = "SELECT * FROM Notifications WHERE ReceiverID = @ReceiverID ORDER BY SendAt DESC";
        using var cmd = DBContext.CreateCommand(sql, conn, new() { { "@ReceiverID", userID } });

        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync();

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            notifications.Add(
                new Notification(
                    reader.GetGuid(0),
                    reader.GetGuid(1),
                    reader.GetString(2),
                    reader.GetDateTime(3),
                    reader.GetBoolean(4),
                    reader.GetBoolean(5),
                    reader.IsDBNull(6) ? (Guid?)null : reader.GetGuid(6)
                )
            );
        }

        return notifications;
    }
}
