namespace VendorApi.DTOs;

public class VendorResponse
{
    public string Code { get; set; }
    public string Name { get; set; }
    public List<VendorProductResponse>  Products { get; set; }
}