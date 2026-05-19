using Backend.Domain.Constants;
using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(
    UserManager<User> userManager,
    ICustomerHistoryService customerHistoryService,
    IVehicleRepository vehicleRepository,
    IStaffCustomerService staffCustomerService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetAll()
    {
        var customers = await userManager.GetUsersInRoleAsync(Roles.Customer);
        var result = customers.Select(c => new
        {
            customerId = c.Id,
            name = c.FullName,
            email = c.Email,
            phone = c.PhoneNumber,
            address = c.Address
        });
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetById(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var roles = await userManager.GetRolesAsync(user);
        if (!roles.Contains(Roles.Customer)) return NotFound();

        return Ok(new
        {
            customerId = user.Id,
            name = user.FullName,
            email = user.Email,
            phone = user.PhoneNumber,
            address = user.Address
        });
    }

    [HttpGet("{id}/overview")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetOverview(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var roles = await userManager.GetRolesAsync(user);
        if (!roles.Contains(Roles.Customer)) return NotFound();

        var overview = await customerHistoryService.GetOverviewAsync(id);
        return Ok(overview);
    }

    [HttpGet("{id}/history")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetHistory(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var roles = await userManager.GetRolesAsync(user);
        if (!roles.Contains(Roles.Customer)) return NotFound();

        var history = await customerHistoryService.GetHistoryAsync(id);
        return Ok(history);
    }

    [HttpGet("me/history")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<IActionResult> GetMyHistory()
    {
        var customerId = currentUserService.UserId;
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Unauthorized();
        }

        var history = await customerHistoryService.GetHistoryAsync(customerId);
        return Ok(history);
    }

    [HttpGet("search")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        var allCustomers = await userManager.GetUsersInRoleAsync(Roles.Customer);

        var vehicleCustomerIds = string.IsNullOrWhiteSpace(term)
            ? new HashSet<string>()
            : vehicleRepository
                .FindByCondition(v => v.VehicleNumber.Contains(term))
                .Select(v => v.CustomerId)
                .ToHashSet();

        var filtered = string.IsNullOrWhiteSpace(term)
            ? allCustomers
            : allCustomers
                .Where(u => u.FullName.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || (u.Email?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)
                         || (u.PhoneNumber?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)
                         || u.Id.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || vehicleCustomerIds.Contains(u.Id))
                .ToList();

        var result = filtered.Select(c => new
        {
            customerId = c.Id,
            name = c.FullName,
            email = c.Email,
            phone = c.PhoneNumber,
            address = c.Address
        });
        return Ok(result);
    }

    [HttpPost("register-with-vehicle")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> RegisterWithVehicle([FromBody] CreateCustomerWithVehicleDto dto)
    {
        var user = await staffCustomerService.RegisterCustomerWithVehicleAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }
}
