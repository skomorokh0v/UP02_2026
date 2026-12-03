namespace ShopApp.Models;

// Сущности справочников, используемые Entity Framework Core.
// В интерфейсе они представляются облегчённой моделью LookupItem.

public class RoleEntity
{
    public int RoleID { get; set; }
    public string RoleName { get; set; } = string.Empty;
}

public class CategoryEntity
{
    public int CategoryID { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class SupplierEntity
{
    public int SupplierID { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ManufacturerEntity
{
    public int ManufacturerID { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class UnitEntity
{
    public int UnitID { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class OrderStatusEntity
{
    public int StatusID { get; set; }
    public string StatusName { get; set; } = string.Empty;
}
