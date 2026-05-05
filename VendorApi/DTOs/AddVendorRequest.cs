namespace VendorApi.DTOs;

public class AddVendorRequest
{
    public string Code { get; set; }
    public string Name { get; set; }
    public List<AddVendorProductRequest> Products { get; set; }
}
public class AddVendorProductRequest
{
    public int Id { get; set; }
    public int Amount { get; set; }
    public decimal PricePerUnit { get; set; }
}