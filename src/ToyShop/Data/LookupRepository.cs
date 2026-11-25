using Microsoft.Data.SqlClient;
using ShopApp.Models;

namespace ShopApp.Data;

public static class LookupRepository
{
    public static List<LookupItem> GetCategories() =>
        GetLookup("SELECT CategoryID, Name FROM Categories ORDER BY Name;");

    public static List<LookupItem> GetSuppliers() =>
        GetLookup("SELECT SupplierID, Name FROM Suppliers ORDER BY Name;");

    public static List<LookupItem> GetManufacturers() =>
        GetLookup("SELECT ManufacturerID, Name FROM Manufacturers ORDER BY Name;");

    public static List<LookupItem> GetUnits() =>
        GetLookup("SELECT UnitID, Name FROM Units ORDER BY Name;");

    public static List<LookupItem> GetStatuses() =>
        GetLookup("SELECT StatusID, StatusName FROM OrderStatuses ORDER BY StatusID;");

    public static List<PickupPoint> GetPickupPoints()
    {
        var points = new List<PickupPoint>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(
            "SELECT PickupPointID, PostalCode, Address FROM PickupPoints ORDER BY PickupPointID;",
            connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            points.Add(new PickupPoint
            {
                PickupPointID = reader.GetInt32(0),
                PostalCode = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                Address = reader.GetString(2)
            });
        }

        return points;
    }

    private static List<LookupItem> GetLookup(string sql)
    {
        var items = new List<LookupItem>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new LookupItem { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        }

        return items;
    }
}
