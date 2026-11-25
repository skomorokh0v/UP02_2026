using Microsoft.Data.SqlClient;

namespace ShopApp.Data;

public static class Database
{
    public static SqlConnection CreateConnection()
    {
        var connection = new SqlConnection(Branding.ConnectionString);
        connection.Open();
        return connection;
    }
}
