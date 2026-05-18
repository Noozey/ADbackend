using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.AdminOnly)]
public class VendorsController(IVendorService vendorService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vendors = await vendorService.GetAllAsync();
        return Ok(vendors);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var vendor = await vendorService.GetByIdAsync(id);
        return vendor == null ? NotFound() : Ok(vendor);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVendorDto dto)
    {
        var vendor = await vendorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = vendor.VendorId }, vendor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateVendorDto dto)
    {
        var vendor = await vendorService.UpdateAsync(id, dto);
        return Ok(vendor);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await vendorService.DeleteAsync(id);
        return result ? NoContent() : NotFound();
    }
}
