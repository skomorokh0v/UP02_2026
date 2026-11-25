namespace ShopApp;

/// <summary>
/// Настройки конкретного приложения (предметной области).
/// Файл заменяется при копировании решения на другую предметную область.
/// </summary>
public static class Branding
{
    public const string AppName = "ToyShop";
    public const string Company = "ООО «Мир игрушек»";
    public const string ShortName = "Мир игрушек";
    public const string Domain = "Продажа игрушек";
    public const string DatabaseName = "ToyShopDB";
    public const string DemoSearch = "набор";
    public const int DemoFilterIndex = 3;

    public const string ConnectionString =
        "Data Source=localhost;Initial Catalog=ToyShopDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
}
