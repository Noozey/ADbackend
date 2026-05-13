using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.StaffOrAdmin)]
public class CustomersController(UserManager<User> userManager) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await userManager.GetUsersInRoleAsync(Roles.Customer);
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var roles = await userManager.GetRolesAsync(user);
        if (!roles.Contains(Roles.Customer)) return NotFound();

        return Ok(user);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        var allCustomers = await userManager.GetUsersInRoleAsync(Roles.Customer);

        if (string.IsNullOrWhiteSpace(term))
            return Ok(allCustomers);

        var filtered = allCustomers
            .Where(u => u.FullName.Contains(term, StringComparison.OrdinalIgnoreCase)
                     || (u.Email?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false))
            .ToList();

        return Ok(filtered);
    }
}
