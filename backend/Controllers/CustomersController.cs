using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.StaffOrAdmin)]
public class CustomersController(ICustomerRepository customerRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await customerRepository.FindAllAsync();
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await customerRepository.GetByIdAsync(id);
        return customer == null ? NotFound() : Ok(customer);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return Ok(await customerRepository.FindAllAsync());

        var customers = await customerRepository.SearchCustomersAsync(term);
        return Ok(customers);
    }
}
