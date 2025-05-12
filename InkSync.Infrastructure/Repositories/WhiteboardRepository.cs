using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;
using InkSync.Infrastructure.DB;
using Microsoft.Data.SqlClient;

namespace InkSync.Infrastructure.Repositories;

public class WhiteboardRepository : IWhiteboardRepository
{
    public async Task CreateWhiteboardAsync(Whiteboard whiteboard, Guid userId)
    {
        using var conn = DBContext.GetConnection();
        const string insertWhiteboardQuery =
            @"
          INSERT INTO Whiteboards (ID, Name, Photo, IsTrashed)
          VALUES (@id, @name, @photo, @isTrashed);
        ";

        const string insertUserLinkQuery =
            @"
          INSERT INTO WhiteboardsUsers (ID, WhiteboardID, UserID, IsOwner)
          VALUES (@linkId, @whiteboardId, @userId, @isOwner);
        ";

        if (conn.State != System.Data.ConnectionState.Open)
            await conn.OpenAsync();

        using var transaction = conn.BeginTransaction();
        try
        {
            using var cmd1 = DBContext.CreateCommand(
                insertWhiteboardQuery,
                conn,
                new()
                {
                    { "@id", whiteboard.ID },
                    { "@name", whiteboard.Name },
                    { "@photo", whiteboard.ImageURL ?? (object)DBNull.Value },
                    { "@isTrashed", whiteboard.IsTrashed },
                },
                transaction
            );
            using var cmd2 = DBContext.CreateCommand(
                insertUserLinkQuery,
                conn,
                new()
                {
                    { "@linkId", Guid.NewGuid() },
                    { "@whiteboardId", whiteboard.ID },
                    { "@userId", userId },
                    { "@isOwner", true },
                },
                transaction
            );

            await cmd1.ExecuteNonQueryAsync();
            await cmd2.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CreateWhiteboardAsync] Transaction failed: {ex.Message}");
            await transaction.RollbackAsync();
            throw;
        }
        finally
        {
            await conn.CloseAsync();
        }
    }

    public async Task<List<Whiteboard>> GetWhiteboardsForUserAsync(Guid userId, string filter)
    {
        var conn = DBContext.GetConnection();

        string baseQuery =
            @"
        SELECT W.* FROM Whiteboards W
        INNER JOIN WhiteboardsUsers WW ON W.ID = WW.WhiteboardID
        WHERE WW.UserID = @userId
    ";

        switch (filter.ToLower())
        {
            case "my":
                baseQuery += " AND WW.IsOwner = 1 AND W.IsTrashed = 0";
                break;
            case "shared":
                baseQuery =
                    @"
            SELECT W.* FROM Whiteboards W
            INNER JOIN WhiteboardsUsers WW ON W.ID = WW.WhiteboardID
            WHERE WW.UserID = @userId AND W.IsTrashed = 0
            AND (
                SELECT COUNT(*) FROM WhiteboardsUsers
                WHERE WhiteboardID = W.ID
            ) > 1
        ";
                break;
            case "trashed":
                baseQuery += " AND W.IsTrashed = 1";
                break;
            case "all":
            default:
                baseQuery += " AND W.IsTrashed = 0";
                break;
        }

        using (var cmd = DBContext.CreateCommand(baseQuery, conn, new() { { "@userId", userId } }))
        {
            var whiteboards = new List<Whiteboard>();

            try
            {
                if (conn.State != System.Data.ConnectionState.Open)
                    await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var wb = new Whiteboard(
                        (Guid)reader["ID"],
                        reader["Name"].ToString()!,
                        reader["Photo"]?.ToString(),
                        (bool)reader["IsTrashed"]
                    );
                    whiteboards.Add(wb);
                }
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }

            return whiteboards;
        }
    }

    public async Task<Whiteboard?> GetWhiteboardByID(Guid id)
    {
        var conn = DBContext.GetConnection();
        string query =
            @"
        SELECT * FROM Whiteboards
        WHERE ID = @id;
        ";

        using (var cmd = DBContext.CreateCommand(query, conn, new() { { "@id", id } }))
        {
            try
            {
                if (conn.State != System.Data.ConnectionState.Open)
                    await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (reader.HasRows)
                    {
                        await reader.ReadAsync();

                        return new Whiteboard(
                            (Guid)reader["ID"],
                            reader["Name"]?.ToString(),
                            reader["Photo"]?.ToString(),
                            (bool)reader["IsTrashed"]
                        );
                    }
                }
            }
            catch (System.Exception)
            {
                throw;
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }
        }

        return null;
    }

    public async Task UpdateWhiteboard(Whiteboard whiteboard)
    {
        var conn = DBContext.GetConnection();

        string query =
            @"
        UPDATE Whiteboards
        SET Name = @name,
            Photo = @photo,
            IsTrashed = @isTrashed
        WHERE ID = @id;
    ";

        using var cmd = DBContext.CreateCommand(
            query,
            conn,
            new()
            {
                { "@id", whiteboard.ID },
                { "@name", whiteboard.Name },
                { "@photo", whiteboard.ImageURL ?? (object)DBNull.Value },
                { "@isTrashed", whiteboard.IsTrashed },
            }
        );

        try
        {
            if (conn.State == System.Data.ConnectionState.Closed)
                await conn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[UpdateWhiteboard] Error: {ex.Message}");
            throw;
        }
        finally
        {
            if (conn is not null)
                await conn.CloseAsync();
        }
    }

    public async Task JoinWhiteboardAsync(Guid whiteboardId, Guid userId, bool isOwner = false)
    {
        using var conn = DBContext.GetConnection();
        string query =
            @"
        INSERT INTO WhiteboardsUsers (ID, WhiteboardID, UserID, IsOwner)
        VALUES (@id, @whiteboardId, @userId, @isOwner);
    ";

        var parameters = new Dictionary<string, object>
        {
            { "@id", Guid.NewGuid() },
            { "@whiteboardId", whiteboardId },
            { "@userId", userId },
            { "@isOwner", isOwner },
        };

        using var cmd = DBContext.CreateCommand(query, conn, parameters);

        try
        {
            if (conn.State != System.Data.ConnectionState.Open)
                await conn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number == 2627) // Unique constraint violation
        {
            throw new ArgumentException("User already joined this whiteboard.");
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Failed to join whiteboard: {ex.Message}");
        }
        finally
        {
            await conn.CloseAsync();
        }
    }

    public async Task DeleteWhiteboardAsync(Guid id)
    {
        using var conn = DBContext.GetConnection();

        const string deleteLinksQuery =
            @"
          DELETE FROM WhiteboardsUsers
          WHERE WhiteboardID = @id;
        ";
        const string deleteBoardQuery =
            @"
          DELETE FROM Whiteboards
          WHERE ID = @id;
        ";

        if (conn.State != System.Data.ConnectionState.Open)
            await conn.OpenAsync();

        using var transaction = conn.BeginTransaction();
        try
        {
            var parameters = new Dictionary<string, object> { { "@id", id } };

            using var cmd1 = DBContext.CreateCommand(
                deleteLinksQuery,
                conn,
                parameters,
                transaction
            );
            using var cmd2 = DBContext.CreateCommand(
                deleteBoardQuery,
                conn,
                parameters,
                transaction
            );

            await cmd1.ExecuteNonQueryAsync();
            await cmd2.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DeleteWhiteboardAsync] Transaction failed: {ex.Message}");
            await transaction.RollbackAsync();
            throw;
        }
        finally
        {
            await conn.CloseAsync();
        }
    }
}
