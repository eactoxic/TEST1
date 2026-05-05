using Microsoft.AspNetCore.Mvc;
using VendorApi.DTOs;
using VendorApi.Exceptions;
using VendorApi.Services;

namespace VendorApi.Controllers;

[ApiController]
[Route("api/vendors")]
public class VendorsController : ControllerBase
{
    private readonly IVendorService _vendorService;

    public VendorsController(IVendorService vendorService)
    {
        _vendorService = vendorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetVendors([FromQuery] string? name)
    {
        var vendors = await _vendorService.GetVendorsAsync(name);
        return Ok(vendors);
    }

    [HttpPost]
    public async Task<IActionResult> AddVendor([FromBody] AddVendorRequest request)
    {
        try
        {
            await _vendorService.AddVendorAsync(request);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }

        return Created("", null);
    }
}