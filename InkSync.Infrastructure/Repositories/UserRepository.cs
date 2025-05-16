using InkSync.Domain.Entities;
using InkSync.Infrastructure.DB;

namespace InkSync.Domain.Repositories;

public class UserRepository : IUserRepository
{
    public async Task<User?> CreateUserAsync(User user)
    {
        var conn = DBContext.GetConnection();

        string query =
            @"
          INSERT INTO Users(ID, FirstName, LastName, Email, PassHash, UserName)
          VALUES (@id, @firstName, @lastName, @email, @passHash, @userName);
        ";

        using (
            var cmd = DBContext.CreateCommand(
                query,
                conn,
                new()
                {
                    { "@id", user.ID },
                    { "@firstName", user.FirstName },
                    { "@lastName", user.LastName },
                    { "@email", user.Email },
                    { "@passHash", user.PassHash },
                    { "@userName", user.UserName },
                }
            )
        )
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                    await conn.OpenAsync();

                await cmd.ExecuteNonQueryAsync();
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }
        }
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        var conn = DBContext.GetConnection();
        string query =
            @"
          SELECT * FROM Users as U
          WHERE U.Email = @email
        ";

        using (var cmd = DBContext.CreateCommand(query, conn, new() { { "@email", email } }))
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                    await conn.OpenAsync();

                User user;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (reader.HasRows)
                    {
                        reader.Read();
                        user = new User(
                            (Guid)reader["ID"],
                            reader["FirstName"].ToString()!,
                            reader["LastName"].ToString()!,
                            reader["UserName"].ToString()!,
                            reader["Email"].ToString()!,
                            reader["PassHash"].ToString()!
                        );
                        return user;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }
        }
    }

    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        var conn = DBContext.GetConnection();
        string query =
            @"
          SELECT * FROM Users as U
          WHERE U.ID = @id
        ";

        using (var cmd = DBContext.CreateCommand(query, conn, new() { { "@id", id } }))
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                    await conn.OpenAsync();

                User user;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (reader.HasRows)
                    {
                        await reader.ReadAsync();
                        user = new User(
                            (Guid)reader["ID"],
                            reader["FirstName"].ToString(),
                            reader["LastName"].ToString(),
                            reader["UserName"].ToString(),
                            reader["Email"].ToString(),
                            reader["PassHash"].ToString(),
                            reader["BirthDay"] is DBNull ? null : (DateTime?)reader["BirthDay"],
                            reader["Role"] is DBNull ? null : reader["Role"].ToString()
                        );
                        return user;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }
        }
    }

    public async Task DeleteUserAsync(Guid id)
    {
        var conn = DBContext.GetConnection();

        string query =
            @"
            DELETE FROM Users
            WHERE ID = @id;
        ";

        using (var cmd = DBContext.CreateCommand(query, conn, new() { { "@id", id } }))
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                    await conn.OpenAsync();

                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (conn is not null)
                    await conn.CloseAsync();
            }
        }
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        using var conn = DBContext.GetConnection();

        const string query =
            @"
        SELECT COUNT(*) 
        FROM Users 
        WHERE Email = @email;
    ";

        using var cmd = DBContext.CreateCommand(
            query,
            conn,
            new Dictionary<string, object> { { "@email", email } }
        );

        try
        {
            if (conn.State == System.Data.ConnectionState.Closed)
                await conn.OpenAsync();

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[EmailExistsAsync] DB error: {ex.Message}");
            return false;
        }
        finally
        {
            await conn.CloseAsync();
        }
    }

    public async Task<IEnumerable<string>> GetUserEmails(string query)
    {
        using var conn = DBContext.GetConnection();

        string sql_query =
            @"
          SELECT Email FROM Users
          WHERE Email LIKE @query;
        ";

        using var cmd = DBContext.CreateCommand(
            sql_query,
            conn,
            new Dictionary<string, object> { { "@query", query + '%' } }
        );

        try
        {
            if (conn.State != System.Data.ConnectionState.Open)
                await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            if (!reader.HasRows)
                return Enumerable.Empty<string>();

            List<string> list = new List<string>();
            while (await reader.ReadAsync())
            {
                list.Add(reader.GetString(0));
            }

            return list;
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
