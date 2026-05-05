namespace VendorApi.DTOs;

public class VendorProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal StickerPrice { get; set; }
    public ProductTypeResponse ProductType { get; set; }
    public MakerResponse Maker { get; set; }
    public VendorOfferResponse VendorOffer { get; set; }
}

public class ProductTypeResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class MakerResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class VendorOfferResponse
{
    public int Amount { get; set; }
    public decimal PricePerUnit { get; set; }
}