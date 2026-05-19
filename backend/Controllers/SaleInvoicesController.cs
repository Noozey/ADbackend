using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SaleInvoicesController(
    ISaleInvoiceService saleInvoiceService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> Create([FromBody] CreateSaleInvoiceDto dto)
    {
        var invoice = await saleInvoiceService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = invoice.InvoiceId }, invoice);
    }

    [HttpPost("me")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<IActionResult> CreateMyInvoice([FromBody] CreateCustomerSaleInvoiceDto dto)
    {
        var customerId = currentUserService.UserId;
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Unauthorized();
        }

        var invoice = await saleInvoiceService.CreateForCustomerAsync(customerId, dto);
        return CreatedAtAction(nameof(GetById), new { id = invoice.InvoiceId }, invoice);
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetAll()
    {
        var invoices = await saleInvoiceService.GetAllAsync();
        return Ok(invoices);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetById(int id)
    {
        var invoice = await saleInvoiceService.GetByIdAsync(id);
        return invoice == null ? NotFound() : Ok(invoice);
    }

    [HttpGet("customer/{customerId}")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetByCustomerId(string customerId)
    {
        var invoices = await saleInvoiceService.GetByCustomerIdAsync(customerId);
        return Ok(invoices);
    }

    [HttpPost("{id}/email")]
    public async Task<IActionResult> SendEmail(int id)
    {
        await saleInvoiceService.SendInvoiceEmailAsync(id);
        return Ok(new { message = "Invoice emailed successfully." });
    }

    [HttpGet("me")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<IActionResult> GetMyInvoices()
    {
        var customerId = currentUserService.UserId;
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Unauthorized();
        }

        var invoices = await saleInvoiceService.GetByCustomerIdAsync(customerId);
        return Ok(invoices);
    }
}
