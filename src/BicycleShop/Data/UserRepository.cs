using Microsoft.EntityFrameworkCore;
using ShopApp.Models;

namespace ShopApp.Data;

public static class UserRepository
{
    public static User? Authenticate(string login, string password)
    {
        using var db = Database.CreateContext();

        return (from u in db.Users.AsNoTracking()
                join r in db.Roles on u.RoleID equals r.RoleID
                where u.Login == login && u.Password == password
                select new User
                {
                    UserID = u.UserID,
                    RoleID = u.RoleID,
                    RoleName = r.RoleName.Trim(),
                    FullName = u.FullName,
                    Login = u.Login,
                    Password = u.Password
                }).FirstOrDefault();
    }

    public static List<User> GetAll()
    {
        using var db = Database.CreateContext();

        return (from u in db.Users.AsNoTracking()
                join r in db.Roles on u.RoleID equals r.RoleID
                orderby r.RoleName, u.FullName
                select new User
                {
                    UserID = u.UserID,
                    RoleID = u.RoleID,
                    RoleName = r.RoleName.Trim(),
                    FullName = u.FullName,
                    Login = u.Login,
                    Password = u.Password
                }).ToList();
    }
}
