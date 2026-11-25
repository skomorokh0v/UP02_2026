using System.Windows.Media.Imaging;
using ShopApp.Services;

namespace ShopApp.Models;

/// <summary>Товар с присоединёнными названиями справочников.</summary>
public class Product
{
    public int ProductID { get; set; }
    public string Article { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int UnitID { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int SupplierID { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int ManufacturerID { get; set; }
    public string ManufacturerName { get; set; } = string.Empty;
    public int CategoryID { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal Discount { get; set; }
    public int Stock { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? PhotoPath { get; set; }

    public decimal FinalPrice => Math.Round(Price * (1m - Discount / 100m), 2);
    public bool HasDiscount => Discount > 0m;
    public bool IsHighDiscount => Discount > 15m;
    public bool IsOutOfStock => Stock <= 0;
    public string PriceText => Price.ToString("N2") + " ₽";
    public string FinalPriceText => FinalPrice.ToString("N2") + " ₽";
    public string DiscountText => Discount.ToString("0.##") + " %";
    public string DisplayName => Article + " — " + Name;
    public string PhotoFullPath => ImageService.GetProductImagePath(PhotoPath);
}
