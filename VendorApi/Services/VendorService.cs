using VendorApi.DTOs;
using VendorApi.Repositories;

namespace VendorApi.Services;

public class VendorService : IVendorService
{
    private readonly IVendorRepository _vendorRepository;

    public VendorService(IVendorRepository vendorRepository)
    {
        _vendorRepository = vendorRepository;
    }

    public Task<List<VendorResponse>> GetVendorsAsync(string? name)
    {
        return _vendorRepository.GetVendorsAsync(name);
    }

    public Task AddVendorAsync(AddVendorRequest request)
    {
        return _vendorRepository.AddVendorAsync(request);
    }
}