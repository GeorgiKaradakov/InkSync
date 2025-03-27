using System.Data;
using Microsoft.Data.SqlClient;

namespace InkSync.Infrastructure.DB;

public static class DBContext
{
    public static SqlConnection GetConnection()
    {
        string connStr = Environment.GetEnvironmentVariable("CONNECTION_STRING")!;
        return new SqlConnection(connStr);
    }

    public static SqlCommand CreateCommand(
        string sql,
        SqlConnection conn,
        Dictionary<string, object>? _parameters = null
    )
    {
        SqlCommand cmd = new SqlCommand(sql, conn);
        if (_parameters is not null)
        {
            foreach (var _params in _parameters)
            {
                var param = cmd.Parameters.AddWithValue(_params.Key, _params.Value ?? DBNull.Value);
                if (_params.Value is Guid)
                    param.SqlDbType = SqlDbType.UniqueIdentifier;
                else if (_params.Value is DateTime)
                    param.SqlDbType = SqlDbType.Date;
                else
                    param.SqlDbType = SqlDbType.VarChar;
            }
        }
        return cmd;
    }
}
