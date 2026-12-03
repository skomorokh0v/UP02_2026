using Microsoft.EntityFrameworkCore;
using ShopApp.Models;

namespace ShopApp.Data;

public static class ProductRepository
{
    public static List<Product> GetAll()
    {
        using var db = Database.CreateContext();

        var query = from p in db.Products.AsNoTracking()
                    join un in db.Units on p.UnitID equals un.UnitID
                    join s in db.Suppliers on p.SupplierID equals s.SupplierID
                    join m in db.Manufacturers on p.ManufacturerID equals m.ManufacturerID
                    join c in db.Categories on p.CategoryID equals c.CategoryID
                    orderby p.ProductID
                    select new Product
                    {
                        ProductID = p.ProductID,
                        Article = p.Article,
                        Name = p.Name,
                        UnitID = p.UnitID,
                        UnitName = un.Name,
                        Price = p.Price,
                        SupplierID = p.SupplierID,
                        SupplierName = s.Name,
                        ManufacturerID = p.ManufacturerID,
                        ManufacturerName = m.Name,
                        CategoryID = p.CategoryID,
                        CategoryName = c.Name,
                        Discount = p.Discount,
                        Stock = p.Stock,
                        Description = p.Description ?? string.Empty,
                        PhotoPath = p.PhotoPath
                    };

        return query.ToList();
    }

    public static Product? GetById(int productId)
    {
        using var db = Database.CreateContext();

        var query = from p in db.Products.AsNoTracking()
                    join un in db.Units on p.UnitID equals un.UnitID
                    join s in db.Suppliers on p.SupplierID equals s.SupplierID
                    join m in db.Manufacturers on p.ManufacturerID equals m.ManufacturerID
                    join c in db.Categories on p.CategoryID equals c.CategoryID
                    where p.ProductID == productId
                    select new Product
                    {
                        ProductID = p.ProductID,
                        Article = p.Article,
                        Name = p.Name,
                        UnitID = p.UnitID,
                        UnitName = un.Name,
                        Price = p.Price,
                        SupplierID = p.SupplierID,
                        SupplierName = s.Name,
                        ManufacturerID = p.ManufacturerID,
                        ManufacturerName = m.Name,
                        CategoryID = p.CategoryID,
                        CategoryName = c.Name,
                        Discount = p.Discount,
                        Stock = p.Stock,
                        Description = p.Description ?? string.Empty,
                        PhotoPath = p.PhotoPath
                    };

        return query.FirstOrDefault();
    }

    public static int Insert(Product product)
    {
        using var db = Database.CreateContext();

        var entity = new Product
        {
            Article = product.Article,
            Name = product.Name,
            UnitID = product.UnitID,
            Price = product.Price,
            SupplierID = product.SupplierID,
            ManufacturerID = product.ManufacturerID,
            CategoryID = product.CategoryID,
            Discount = product.Discount,
            Stock = product.Stock,
            Description = string.IsNullOrWhiteSpace(product.Description) ? null! : product.Description,
            PhotoPath = string.IsNullOrWhiteSpace(product.PhotoPath) ? null : product.PhotoPath
        };

        db.Products.Add(entity);
        db.SaveChanges();

        product.ProductID = entity.ProductID;
        return entity.ProductID;
    }

    public static void Update(Product product)
    {
        using var db = Database.CreateContext();

        var entity = db.Products.Find(product.ProductID)
            ?? throw new InvalidOperationException("Товар с указанным кодом не найден.");

        entity.Article = product.Article;
        entity.Name = product.Name;
        entity.UnitID = product.UnitID;
        entity.Price = product.Price;
        entity.SupplierID = product.SupplierID;
        entity.ManufacturerID = product.ManufacturerID;
        entity.CategoryID = product.CategoryID;
        entity.Discount = product.Discount;
        entity.Stock = product.Stock;
        entity.Description = string.IsNullOrWhiteSpace(product.Description) ? null! : product.Description;
        entity.PhotoPath = string.IsNullOrWhiteSpace(product.PhotoPath) ? null : product.PhotoPath;

        db.SaveChanges();
    }

    public static void Delete(int productId)
    {
        using var db = Database.CreateContext();

        var entity = db.Products.Find(productId);
        if (entity is null)
        {
            return;
        }

        db.Products.Remove(entity);
        db.SaveChanges();
    }

    public static bool IsUsedInOrders(int productId)
    {
        using var db = Database.CreateContext();
        return db.OrderItems.Any(i => i.ProductID == productId);
    }

    public static bool ArticleExists(string article, int? exceptProductId)
    {
        using var db = Database.CreateContext();

        var exceptId = exceptProductId ?? 0;
        return db.Products.Any(p => p.Article == article && p.ProductID != exceptId);
    }
}
