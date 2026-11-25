using Microsoft.Data.SqlClient;
using ShopApp.Models;

namespace ShopApp.Data;

public static class UserRepository
{
    public static User? Authenticate(string login, string password)
    {
        const string sql = """
            SELECT u.UserID, u.RoleID, r.RoleName, u.FullName, u.Login, u.Password
            FROM Users u
            JOIN Roles r ON r.RoleID = u.RoleID
            WHERE u.Login = @login AND u.Password = @password;
            """;

        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@login", login);
        command.Parameters.AddWithValue("@password", password);

        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public static List<User> GetAll()
    {
        const string sql = """
            SELECT u.UserID, u.RoleID, r.RoleName, u.FullName, u.Login, u.Password
            FROM Users u
            JOIN Roles r ON r.RoleID = u.RoleID
            ORDER BY r.RoleName, u.FullName;
            """;

        var users = new List<User>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(Map(reader));
        }

        return users;
    }

    private static User Map(SqlDataReader reader)
    {
        return new User
        {
            UserID = reader.GetInt32(0),
            RoleID = reader.GetInt32(1),
            RoleName = reader.GetString(2).Trim(),
            FullName = reader.GetString(3),
            Login = reader.GetString(4),
            Password = reader.GetString(5)
        };
    }
}
