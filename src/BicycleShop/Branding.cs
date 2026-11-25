namespace ShopApp;

/// <summary>
/// Настройки конкретного приложения (предметной области).
/// Файл заменяется при копировании решения на другую предметную область.
/// </summary>
public static class Branding
{
    public const string AppName = "BicycleShop";
    public const string Company = "ООО «ВелосипедДрайв»";
    public const string ShortName = "ВелосипедДрайв";
    public const string Domain = "Продажа велосипедов";
    public const string DatabaseName = "BicycleShopDB";
    public const string DemoSearch = "велосипед";
    public const int DemoFilterIndex = 3;

    public const string ConnectionString =
        "Data Source=localhost;Initial Catalog=BicycleShopDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
}
