using InkSync.Domain.Entities;
using InkSync.Domain.Repositories;
using InkSync.Infrastructure.DB;

namespace InkSync.Infrastructure.Repositories;

public class TokenRepository : ITokenRepository
{
    public async Task<string?> SaveRefreshTokenAsync(UserTokens refreshToken)
    {
        var conn = DBContext.GetConnection();

        string query =
            @"
        INSERT INTO UserTokens(ID, UserID, RefreshToken, ExpiresAt, IsRevoked, RevokedAt, DeviceInfo, IpAddress)
        VALUES
        (@id, @userId, @refreshToken, @expiresAt, @isRevoked, @revokedAt, @deviceInfo, @ipAddress);
        ";

        using (
            var cmd = DBContext.CreateCommand(
                query,
                conn,
                new()
                {
                    { "@id", refreshToken.Id },
                    { "@userId", refreshToken.UserId },
                    { "@refreshToken", refreshToken.Token },
                    { "@expiresAt", refreshToken.ExpiresAt },
                    { "@isRevoked", refreshToken.IsRevoked },
                    { "@revokedAt", refreshToken.RevokedAt },
                    { "@deviceInfo", refreshToken.DeviceInfo },
                    { "@ipAddress", refreshToken.IpAddress },
                }
            )
        )
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                    await conn.OpenAsync();

                await cmd.ExecuteNonQueryAsync();
                return refreshToken.Token;
            }
            catch (System.Exception ex)
            {
                throw new ArgumentException(
                    "There was a problem on our end. Please try again! ",
                    ex.Message
                );
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }
        }
    }

    public async Task<UserTokens?> GetRefreshTokenAsync(string token)
    {
        var conn = DBContext.GetConnection();

        string query =
            @"
            SELECT * FROM UserTokens
            WHERE RefreshToken = @refreshToken;
                    ";

        using (var cmd = DBContext.CreateCommand(query, conn, new() { { "@refreshToken", token } }))
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                    await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (reader.HasRows)
                    {
                        await reader.ReadAsync();
                        return new UserTokens(
                            (Guid)reader["ID"],
                            (Guid)reader["UserID"],
                            reader["RefreshToken"].ToString()!,
                            (DateTime)reader["ExpiresAt"],
                            (bool)reader["IsRevoked"],
                            reader["RevokedAt"] is DBNull ? null : (DateTime?)reader["RevokedAt"],
                            reader["DeviceInfo"] is DBNull ? null : reader["DeviceInfo"].ToString(),
                            reader["IpAddress"] is DBNull ? null : reader["IpAddress"].ToString()
                        );
                    }
                    else
                        return null;
                }
            }
            catch (System.Exception ex)
            {
                throw new ArgumentException(
                    "There was a problem on our end. Please try again! ",
                    ex.Message
                );
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }
        }
    }

    public async Task RevokeRefreshTokenAsync(string token)
    {
        var conn = DBContext.GetConnection();

        string query =
            @"
              UPDATE UserTokens
              SET IsRevoked = 1, RevokedAt = GETDATE()
              WHERE RefreshToken = @token;
                    ";

        using (var cmd = DBContext.CreateCommand(query, conn, new() { { "@token", token } }))
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                    await conn.OpenAsync();

                await cmd.ExecuteNonQueryAsync();
            }
            catch (System.Exception ex)
            {
                throw new ArgumentException(
                    "There was a problem on our end. Please try again! ",
                    ex.Message
                );
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }
        }
    }

    public async Task<bool> IsRefreshTokenValid(string token)
    {
        var refreshToken = await GetRefreshTokenAsync(token);
        return refreshToken is not null
            && !refreshToken.IsRevoked
            && refreshToken.ExpiresAt > DateTime.UtcNow;
    }

    public async Task UpdateRefreshToken(string oldToken, string token, DateTime expiresAt)
    {
        var conn = DBContext.GetConnection();

        string query =
            @"
        UPDATE UserTokens 
        SET RefreshToken = @token, ExpiresAt = @date, IsRevoked = 0, RevokedAt = NULL, DeviceInfo = NULL, IpAddress = NULL
        WHERE ID = @id;
        ";

        var refreshToken = await GetRefreshTokenAsync(oldToken);
        if (refreshToken is null)
            throw new ArgumentException("Invalis refresh token!");

        using (
            var cmd = DBContext.CreateCommand(
                query,
                conn,
                new()
                {
                    { "@id", refreshToken.Id },
                    { "@token", token },
                    { "@date", expiresAt },
                }
            )
        )
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                    await conn.OpenAsync();

                await cmd.ExecuteNonQueryAsync();
            }
            catch (System.Exception ex)
            {
                throw new ArgumentException(
                    "There was a problem on our end. Please try again! ",
                    ex.Message
                );
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }
        }
    }
}
