namespace ShopApp.Models;

public class PickupPoint
{
    public int PickupPointID { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public string DisplayName => string.IsNullOrWhiteSpace(PostalCode) ? Address : PostalCode + ", " + Address;
}
