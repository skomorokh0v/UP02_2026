namespace ShopApp.Models;

public class Order
{
    public int OrderID { get; set; }
    public int OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime DeliveryDate { get; set; }
    public int PickupPointID { get; set; }
    public string PickupAddress { get; set; } = string.Empty;
    public int UserID { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ReceiveCode { get; set; } = string.Empty;
    public int StatusID { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string ItemsDisplay { get; set; } = string.Empty;

    public string OrderDateText => OrderDate.ToString("dd.MM.yyyy");
    public string DeliveryDateText => DeliveryDate.ToString("dd.MM.yyyy");
}
