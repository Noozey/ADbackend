using System.Security.Claims;
using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API.Controllers;

[ApiController]
[Route("api/purchaseinvoices")]
[Authorize(Roles = "Admin,Staff")]
public class PurchaseInvoicesController(IPurchaseInvoiceService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreatePurchaseInvoiceDto dto)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new Exception("Unauthorized");
        var result = await service.CreateAsync(dto, adminId);
        return CreatedAtAction(nameof(GetById), new { id = result.PurchaseInvoiceId }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        await service.GetByIdAsync(id) is { } r ? Ok(r) : NotFound();

    [HttpGet("vendor/{vendorId:int}")]
    public async Task<IActionResult> GetByVendor(int vendorId) =>
    Ok(await service.GetByVendorAsync(vendorId));
}