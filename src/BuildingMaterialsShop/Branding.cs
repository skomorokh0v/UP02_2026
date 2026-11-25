namespace ShopApp;

/// <summary>
/// Настройки конкретного приложения (предметной области).
/// Файл заменяется при копировании решения на другую предметную область.
/// </summary>
public static class Branding
{
    public const string AppName = "BuildingMaterialsShop";
    public const string Company = "ООО «СтройМастер»";
    public const string ShortName = "СтройМастер";
    public const string Domain = "Продажа строительных материалов";
    public const string DatabaseName = "BuildingMaterialsShopDB";
    public const string DemoSearch = "";
    public const int DemoFilterIndex = 2;

    public const string ConnectionString =
        "Data Source=localhost;Initial Catalog=BuildingMaterialsShopDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
}
