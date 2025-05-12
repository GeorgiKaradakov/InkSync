using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;
using InkSync.Infrastructure.DB;

namespace InkSync.Infrastructure.Repositories;

public class InviteRepository : IInviteRepository
{
    public async Task<Invite?> CheckIfInviteIsForUser(string InviterEmail)
    {
        var sql =
            @"
            SELECT TOP 1 i.ID, i.InviterID, i.InviteeID, i.Role, i.WhiteboardID
            FROM Invites i
            JOIN Users u ON i.InviterID = u.ID
            WHERE u.Email = @InviterEmail";

        var parameters = new Dictionary<string, object> { { "@InviterEmail", InviterEmail } };

        using var conn = DBContext.GetConnection();
        using var cmd = DBContext.CreateCommand(sql, conn, parameters);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Invite(
                reader.GetGuid(0),
                reader.GetGuid(1),
                reader.IsDBNull(2) ? null : reader.GetGuid(2),
                reader.GetString(3),
                reader.GetGuid(4)
            );
        }

        return null;
    }

    public async Task<Invite?> CheckIfInviteIsForUser(string InviterEmail, string InviteeEmail)
    {
        var sql =
            @"
            SELECT TOP 1 i.ID, i.InviterID, i.InviteeID, i.Role, i.WhiteboardID
            FROM Invites i
            JOIN Users u1 ON i.InviterID = u1.ID
            JOIN Users u2 ON i.InviteeID = u2.ID
            WHERE u1.Email = @InviterEmail AND u2.Email = @InviteeEmail";

        var parameters = new Dictionary<string, object>
        {
            { "@InviterEmail", InviterEmail },
            { "@InviteeEmail", InviteeEmail },
        };

        using var conn = DBContext.GetConnection();
        using var cmd = DBContext.CreateCommand(sql, conn, parameters);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Invite(
                reader.GetGuid(0),
                reader.GetGuid(1),
                reader.IsDBNull(2) ? null : reader.GetGuid(2),
                reader.GetString(3),
                reader.GetGuid(4)
            );
        }

        return null;
    }

    public async Task CreateInvite(Invite invite)
    {
        var conn = DBContext.GetConnection();
        string query =
            @"
            INSERT INTO Invites (ID, InviterID, InviteeID, Role, WhiteboardID)
            VALUES (@ID, @InviterID, @InviteeID, @Role, @WhiteboardID)";

        using var cmd = DBContext.CreateCommand(
            query,
            conn,
            new Dictionary<string, object>
            {
                { "@ID", invite.ID },
                { "@InviterID", invite.InviterID },
                { "@InviteeID", invite.InviteeID },
                { "@Role", invite.Role },
                { "@WhiteboardID", invite.WhiteboardID },
            }
        );

        try
        {
            if (conn.State != System.Data.ConnectionState.Open)
                await conn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task DeleteInvite(Guid ID)
    {
        var conn = DBContext.GetConnection();
        string query = @"DELETE FROM Invites WHERE ID = @ID";

        using var cmd = DBContext.CreateCommand(
            query,
            conn,
            new Dictionary<string, object> { { "@ID", ID } }
        );

        try
        {
            if (conn.State != System.Data.ConnectionState.Open)
                await conn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task<Invite?> GetInvite(Guid ID)
    {
        var conn = DBContext.GetConnection();
        string query =
            "SELECT ID, InviterID, InviteeID, Role, WhiteboardID FROM Invites WHERE ID = @ID";

        using var cmd = DBContext.CreateCommand(
            query,
            conn,
            new Dictionary<string, object> { { "@ID", ID } }
        );

        try
        {
            if (conn.State != System.Data.ConnectionState.Open)
                await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var invite = new Invite(
                    reader.GetGuid(0),
                    reader.GetGuid(1),
                    reader.IsDBNull(2) ? null : reader.GetGuid(2),
                    reader.GetString(3),
                    reader.GetGuid(4)
                );
                return invite;
            }
            else
                return null;
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task<Invite?> GetInvite(string InviterEmail, string InviteeEmail)
    {
        var conn = DBContext.GetConnection();
        string query =
            @"
            SELECT i.ID, i.InviterID, i.InviteeID, i.Role, i.WhiteboardID
            FROM Invites i
            JOIN Users u1 ON i.InviterID = u1.ID
            JOIN Users u2 ON i.InviteeID = u2.ID
            WHERE u1.Email = @InviterEmail AND u2.Email = @InviteeEmail";

        using var cmd = DBContext.CreateCommand(
            query,
            conn,
            new Dictionary<string, object>
            {
                { "@InviterEmail", InviterEmail },
                { "@InviteeEmail", InviteeEmail },
            }
        );

        try
        {
            if (conn.State != System.Data.ConnectionState.Open)
                await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Invite(
                    reader.GetGuid(0),
                    reader.GetGuid(1),
                    reader.IsDBNull(2) ? null : reader.GetGuid(2),
                    reader.GetString(3),
                    reader.GetGuid(4)
                );
            }
            else
                return null;
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
