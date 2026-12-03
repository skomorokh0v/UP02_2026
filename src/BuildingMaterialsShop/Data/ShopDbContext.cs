using Microsoft.EntityFrameworkCore;
using ShopApp.Models;

namespace ShopApp.Data;

/// <summary>
/// Контекст Entity Framework Core для базы данных торгового предприятия.
/// Схема соответствует скриптам db/&lt;предметная область&gt;/schema.sql.
/// </summary>
public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RoleEntity> Roles => Set<RoleEntity>();
    public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
    public DbSet<SupplierEntity> Suppliers => Set<SupplierEntity>();
    public DbSet<ManufacturerEntity> Manufacturers => Set<ManufacturerEntity>();
    public DbSet<UnitEntity> Units => Set<UnitEntity>();
    public DbSet<OrderStatusEntity> OrderStatuses => Set<OrderStatusEntity>();
    public DbSet<PickupPoint> PickupPoints => Set<PickupPoint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(p => p.ProductID);
            entity.Property(p => p.ProductID).ValueGeneratedOnAdd();
            entity.Property(p => p.Article).HasMaxLength(20).IsRequired();
            entity.Property(p => p.Name).HasMaxLength(300).IsRequired();
            entity.Property(p => p.Price).HasPrecision(10, 2);
            entity.Property(p => p.Discount).HasPrecision(5, 2);
            entity.Property(p => p.Description).IsRequired(false);
            entity.Property(p => p.PhotoPath).HasMaxLength(260).IsRequired(false);

            // Вычисляемые и присоединяемые в запросах свойства не являются колонками.
            entity.Ignore(p => p.UnitName);
            entity.Ignore(p => p.SupplierName);
            entity.Ignore(p => p.ManufacturerName);
            entity.Ignore(p => p.CategoryName);
            entity.Ignore(p => p.FinalPrice);
            entity.Ignore(p => p.HasDiscount);
            entity.Ignore(p => p.IsHighDiscount);
            entity.Ignore(p => p.IsOutOfStock);
            entity.Ignore(p => p.PriceText);
            entity.Ignore(p => p.FinalPriceText);
            entity.Ignore(p => p.DiscountText);
            entity.Ignore(p => p.DisplayName);
            entity.Ignore(p => p.PhotoFullPath);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(o => o.OrderID);
            entity.Property(o => o.OrderID).ValueGeneratedOnAdd();
            entity.Property(o => o.OrderNumber).IsRequired();
            entity.Property(o => o.OrderDate).HasColumnType("date").IsRequired();
            entity.Property(o => o.DeliveryDate).HasColumnType("date").IsRequired();
            entity.Property(o => o.ReceiveCode).HasMaxLength(10).IsRequired();

            entity.Ignore(o => o.PickupAddress);
            entity.Ignore(o => o.CustomerName);
            entity.Ignore(o => o.StatusName);
            entity.Ignore(o => o.ItemsDisplay);
            entity.Ignore(o => o.OrderDateText);
            entity.Ignore(o => o.DeliveryDateText);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");
            entity.HasKey(i => i.OrderItemID);
            entity.Property(i => i.OrderItemID).ValueGeneratedOnAdd();

            entity.Ignore(i => i.Article);
            entity.Ignore(i => i.ProductName);
            entity.Ignore(i => i.Price);
            entity.Ignore(i => i.Sum);
            entity.Ignore(i => i.PriceText);
            entity.Ignore(i => i.SumText);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(u => u.UserID);
            entity.Property(u => u.UserID).ValueGeneratedOnAdd();
            entity.Property(u => u.FullName).HasMaxLength(150).IsRequired();
            entity.Property(u => u.Login).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Password).HasMaxLength(100).IsRequired();

            entity.Ignore(u => u.RoleName);
            entity.Ignore(u => u.DisplayName);
        });

        modelBuilder.Entity<RoleEntity>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasKey(r => r.RoleID);
            entity.Property(r => r.RoleID).ValueGeneratedOnAdd();
            entity.Property(r => r.RoleName).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<CategoryEntity>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(c => c.CategoryID);
            entity.Property(c => c.CategoryID).ValueGeneratedOnAdd();
            entity.Property(c => c.Name).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<SupplierEntity>(entity =>
        {
            entity.ToTable("Suppliers");
            entity.HasKey(s => s.SupplierID);
            entity.Property(s => s.SupplierID).ValueGeneratedOnAdd();
            entity.Property(s => s.Name).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<ManufacturerEntity>(entity =>
        {
            entity.ToTable("Manufacturers");
            entity.HasKey(m => m.ManufacturerID);
            entity.Property(m => m.ManufacturerID).ValueGeneratedOnAdd();
            entity.Property(m => m.Name).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<UnitEntity>(entity =>
        {
            entity.ToTable("Units");
            entity.HasKey(u => u.UnitID);
            entity.Property(u => u.UnitID).ValueGeneratedOnAdd();
            entity.Property(u => u.Name).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<OrderStatusEntity>(entity =>
        {
            entity.ToTable("OrderStatuses");
            entity.HasKey(s => s.StatusID);
            entity.Property(s => s.StatusID).ValueGeneratedOnAdd();
            entity.Property(s => s.StatusName).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<PickupPoint>(entity =>
        {
            entity.ToTable("PickupPoints");
            entity.HasKey(p => p.PickupPointID);
            entity.Property(p => p.PickupPointID).ValueGeneratedOnAdd();
            entity.Property(p => p.PostalCode).HasMaxLength(10).IsRequired(false);
            entity.Property(p => p.Address).HasMaxLength(200).IsRequired();

            entity.Ignore(p => p.DisplayName);
        });
    }
}
