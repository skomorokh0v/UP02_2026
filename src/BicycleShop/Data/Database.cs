using Microsoft.EntityFrameworkCore;

namespace ShopApp.Data;

/// <summary>
/// Создание контекста Entity Framework Core с едиными параметрами подключения.
/// </summary>
public static class Database
{
    private static readonly DbContextOptions<ShopDbContext> Options =
        new DbContextOptionsBuilder<ShopDbContext>()
            .UseSqlServer(Branding.ConnectionString)
            .Options;

    public static ShopDbContext CreateContext() => new(Options);
}
