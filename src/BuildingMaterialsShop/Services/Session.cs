using ShopApp.Models;

namespace ShopApp.Services;

/// <summary>Текущая сессия пользователя. Для гостя CurrentUser = null.</summary>
public static class Session
{
    public static User? CurrentUser { get; set; }

    public static bool IsGuest => CurrentUser is null;
    public static bool IsAdmin => CurrentUser?.RoleName == "Администратор";
    public static bool IsManager => CurrentUser?.RoleName == "Менеджер";
    public static bool IsClient => CurrentUser?.RoleName == "Авторизированный клиент";

    public static bool CanSearch => IsAdmin || IsManager;
    public static bool CanViewOrders => IsAdmin || IsManager;
    public static bool CanEditProducts => IsAdmin;
    public static bool CanEditOrders => IsAdmin;

    public static string DisplayName => CurrentUser?.FullName ?? "Гость";
    public static string RoleName => CurrentUser?.RoleName ?? "Гость";
}
