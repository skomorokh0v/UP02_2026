namespace ShopApp.Models;

public class User
{
    public int UserID { get; set; }
    public int RoleID { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public string DisplayName => FullName + " (" + RoleName + ")";
}
