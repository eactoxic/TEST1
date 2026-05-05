using VendorApi.DTOs;

namespace VendorApi.Services;

public interface IVendorService
{
    Task<List<VendorResponse>> GetVendorsAsync(string? name);
    Task AddVendorAsync(AddVendorRequest request);
}