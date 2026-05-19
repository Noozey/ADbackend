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

    [HttpGet("paged")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var invoices = await saleInvoiceService.GetPagedAsync(page, pageSize);
        return Ok(invoices);
    }

    [HttpPut("{id}/payment-status")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> UpdatePaymentStatus(int id, [FromBody] UpdateSaleInvoicePaymentStatusDto dto)
    {
        try
        {
            var invoice = await saleInvoiceService.UpdatePaymentStatusAsync(id, dto.PaymentStatus);
            return Ok(invoice);
        }
        catch (Backend.Application.Exceptions.NotFoundException)
        {
            return NotFound();
        }
        catch (Backend.Application.Exceptions.BadRequestException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]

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
