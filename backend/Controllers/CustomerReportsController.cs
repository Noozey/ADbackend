using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.StaffOrAdmin)]
public class CustomerReportsController(ICustomerReportService customerReportService) : ControllerBase
{
    [HttpGet("high-spenders")]
    public async Task<ActionResult<List<HighSpenderReportDto>>> GetHighSpenders(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int maxResults = 1000)
    {
        if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
            return BadRequest("fromDate must be before or equal to toDate");

        var results = await customerReportService.GetHighSpendersAsync(fromDate, toDate, maxResults);
        return Ok(results);
    }

    [HttpGet("regular-customers")]
    public async Task<ActionResult<List<RegularCustomerReportDto>>> GetRegularCustomers(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int maxResults = 1000)
    {
        if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
            return BadRequest("fromDate must be before or equal to toDate");

        var results = await customerReportService.GetRegularCustomersAsync(fromDate, toDate, maxResults);
        return Ok(results);
    }

    [HttpGet("pending-credits")]
    public async Task<ActionResult<List<PendingCreditReportDto>>> GetPendingCredits(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int maxResults = 1000)
    {
        if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
            return BadRequest("fromDate must be before or equal to toDate");

        var results = await customerReportService.GetPendingCreditsAsync(fromDate, toDate, maxResults);
        return Ok(results);
    }
}
