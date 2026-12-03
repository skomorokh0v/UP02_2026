using Microsoft.EntityFrameworkCore;
using ShopApp.Models;

namespace ShopApp.Data;

public static class LookupRepository
{
    public static List<LookupItem> GetCategories()
    {
        using var db = Database.CreateContext();
        return db.Categories.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new LookupItem { Id = c.CategoryID, Name = c.Name })
            .ToList();
    }

    public static List<LookupItem> GetSuppliers()
    {
        using var db = Database.CreateContext();
        return db.Suppliers.AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new LookupItem { Id = s.SupplierID, Name = s.Name })
            .ToList();
    }

    public static List<LookupItem> GetManufacturers()
    {
        using var db = Database.CreateContext();
        return db.Manufacturers.AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new LookupItem { Id = m.ManufacturerID, Name = m.Name })
            .ToList();
    }

    public static List<LookupItem> GetUnits()
    {
        using var db = Database.CreateContext();
        return db.Units.AsNoTracking()
            .OrderBy(u => u.Name)
            .Select(u => new LookupItem { Id = u.UnitID, Name = u.Name })
            .ToList();
    }

    public static List<LookupItem> GetStatuses()
    {
        using var db = Database.CreateContext();
        return db.OrderStatuses.AsNoTracking()
            .OrderBy(s => s.StatusID)
            .Select(s => new LookupItem { Id = s.StatusID, Name = s.StatusName })
            .ToList();
    }

    public static List<PickupPoint> GetPickupPoints()
    {
        using var db = Database.CreateContext();
        return db.PickupPoints.AsNoTracking()
            .OrderBy(p => p.PickupPointID)
            .Select(p => new PickupPoint
            {
                PickupPointID = p.PickupPointID,
                PostalCode = p.PostalCode ?? string.Empty,
                Address = p.Address
            })
            .ToList();
    }
}
