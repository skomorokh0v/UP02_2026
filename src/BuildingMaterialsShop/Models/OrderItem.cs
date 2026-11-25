namespace ShopApp.Models;

public class OrderItem
{
    public int OrderItemID { get; set; }
    public int OrderID { get; set; }
    public int ProductID { get; set; }
    public string Article { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public decimal Sum => Price * Quantity;
    public string PriceText => Price.ToString("N2") + " ₽";
    public string SumText => Sum.ToString("N2") + " ₽";
}
