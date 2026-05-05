using VendorApi.DTOs;

namespace VendorApi.Repositories;

public interface IVendorRepository
{
    Task<List<VendorResponse>> GetVendorsAsync(string? name);
    Task AddVendorAsync(AddVendorRequest request);
}