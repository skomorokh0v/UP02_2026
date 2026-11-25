using Microsoft.Data.SqlClient;
using ShopApp.Models;

namespace ShopApp.Data;

public static class ProductRepository
{
    private const string SelectSql = """
        SELECT p.ProductID, p.Article, p.Name, p.UnitID, un.Name AS UnitName,
               p.Price, p.SupplierID, s.Name AS SupplierName,
               p.ManufacturerID, m.Name AS ManufacturerName,
               p.CategoryID, c.Name AS CategoryName,
               p.Discount, p.Stock, p.Description, p.PhotoPath
        FROM Products p
        JOIN Units un ON un.UnitID = p.UnitID
        JOIN Suppliers s ON s.SupplierID = p.SupplierID
        JOIN Manufacturers m ON m.ManufacturerID = p.ManufacturerID
        JOIN Categories c ON c.CategoryID = p.CategoryID
        """;

    public static List<Product> GetAll()
    {
        var products = new List<Product>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(SelectSql + " ORDER BY p.ProductID;", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(Map(reader));
        }

        return products;
    }

    public static Product? GetById(int productId)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(SelectSql + " WHERE p.ProductID = @id;", connection);
        command.Parameters.AddWithValue("@id", productId);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public static int Insert(Product product)
    {
        const string sql = """
            INSERT INTO Products
                (Article, Name, UnitID, Price, SupplierID, ManufacturerID, CategoryID,
                 Discount, Stock, Description, PhotoPath)
            OUTPUT INSERTED.ProductID
            VALUES
                (@article, @name, @unitId, @price, @supplierId, @manufacturerId, @categoryId,
                 @discount, @stock, @description, @photoPath);
            """;

        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddParameters(command, product);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public static void Update(Product product)
    {
        const string sql = """
            UPDATE Products SET
                Article = @article,
                Name = @name,
                UnitID = @unitId,
                Price = @price,
                SupplierID = @supplierId,
                ManufacturerID = @manufacturerId,
                CategoryID = @categoryId,
                Discount = @discount,
                Stock = @stock,
                Description = @description,
                PhotoPath = @photoPath
            WHERE ProductID = @id;
            """;

        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddParameters(command, product);
        command.Parameters.AddWithValue("@id", product.ProductID);
        command.ExecuteNonQuery();
    }

    public static void Delete(int productId)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("DELETE FROM Products WHERE ProductID = @id;", connection);
        command.Parameters.AddWithValue("@id", productId);
        command.ExecuteNonQuery();
    }

    public static bool IsUsedInOrders(int productId)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT COUNT(*) FROM OrderItems WHERE ProductID = @id;", connection);
        command.Parameters.AddWithValue("@id", productId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public static bool ArticleExists(string article, int? exceptProductId)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(
            "SELECT COUNT(*) FROM Products WHERE Article = @article AND (@id IS NULL OR ProductID <> @id);",
            connection);
        command.Parameters.AddWithValue("@article", article);
        command.Parameters.AddWithValue("@id", (object?)exceptProductId ?? DBNull.Value);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static void AddParameters(SqlCommand command, Product product)
    {
        command.Parameters.AddWithValue("@article", product.Article);
        command.Parameters.AddWithValue("@name", product.Name);
        command.Parameters.AddWithValue("@unitId", product.UnitID);
        command.Parameters.AddWithValue("@price", product.Price);
        command.Parameters.AddWithValue("@supplierId", product.SupplierID);
        command.Parameters.AddWithValue("@manufacturerId", product.ManufacturerID);
        command.Parameters.AddWithValue("@categoryId", product.CategoryID);
        command.Parameters.AddWithValue("@discount", product.Discount);
        command.Parameters.AddWithValue("@stock", product.Stock);
        command.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(product.Description)
            ? (object)DBNull.Value
            : product.Description);
        command.Parameters.AddWithValue("@photoPath", string.IsNullOrWhiteSpace(product.PhotoPath)
            ? (object)DBNull.Value
            : product.PhotoPath);
    }

    private static Product Map(SqlDataReader reader)
    {
        return new Product
        {
            ProductID = reader.GetInt32(0),
            Article = reader.GetString(1),
            Name = reader.GetString(2),
            UnitID = reader.GetInt32(3),
            UnitName = reader.GetString(4),
            Price = reader.GetDecimal(5),
            SupplierID = reader.GetInt32(6),
            SupplierName = reader.GetString(7),
            ManufacturerID = reader.GetInt32(8),
            ManufacturerName = reader.GetString(9),
            CategoryID = reader.GetInt32(10),
            CategoryName = reader.GetString(11),
            Discount = reader.GetDecimal(12),
            Stock = reader.GetInt32(13),
            Description = reader.IsDBNull(14) ? string.Empty : reader.GetString(14),
            PhotoPath = reader.IsDBNull(15) ? null : reader.GetString(15)
        };
    }
}
