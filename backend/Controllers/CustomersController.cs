using backend.DTOs;
using Backend.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

/// <summary>
/// Customer lookup and history endpoints for staff.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomersController(AppDbContext db) => _db = db;

    /// <summary>
    /// Gets customer details, vehicles, and service history.
    /// </summary>
    /// <param name="id">Customer identifier.</param>
    /// <returns>Customer detail payload.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDetailDto>> GetCustomerDetails(int id)
    {
        var customer = await _db.Customers
            .Include(c => c.Vehicles)
            .Include(c => c.ServiceRecords)
                .ThenInclude(sr => sr.Vehicle)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer is null) return NotFound();

        var dto = new CustomerDetailDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address,
            CreatedAt = customer.CreatedAt,
            Vehicles = customer.Vehicles.Select(v => new VehicleDto
            {
                Id = v.Id,
                VehicleNumber = v.VehicleNumber,
                Make = v.Make,
                Model = v.Model,
                Year = v.Year,
                Color = v.Color
            }).ToList(),
            ServiceHistory = customer.ServiceRecords
                .OrderByDescending(sr => sr.ServiceDate)
                .Select(sr => new ServiceRecordDto
                {
                    Id = sr.Id,
                    Description = sr.Description,
                    ServiceDate = sr.ServiceDate,
                    Cost = sr.Cost,
                    PartsUsed = sr.PartsUsed,
                    VehicleNumber = sr.Vehicle != null ? sr.Vehicle.VehicleNumber : string.Empty
                }).ToList()
        };

        return dto;
    }

    /// <summary>
    /// Searches customers by vehicle number, phone, ID, or name.
    /// </summary>
    /// <param name="q">Search term.</param>
    /// <returns>Matching customers.</returns>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<CustomerSearchResultDto>>> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest("Search query 'q' is required.");

        var query = q.Trim().ToLower();

        // Try parsing as numeric ID
        int.TryParse(query, out int searchId);

        var customers = await _db.Customers
            .Include(c => c.Vehicles)
            .Where(c =>
                c.Id == searchId ||
                c.Name.ToLower().Contains(query) ||
                c.Phone.Contains(query) ||
                c.Vehicles.Any(v => v.VehicleNumber.ToLower().Contains(query))
            )
            .ToListAsync();

        var results = customers.Select(c => new CustomerSearchResultDto
        {
            Id = c.Id,
            Name = c.Name,
            Phone = c.Phone,
            Email = c.Email,
            VehicleNumbers = c.Vehicles.Select(v => v.VehicleNumber).ToList()
        }).ToList();

        return results;
    }

    /// <summary>
    /// Gets service history for a customer.
    /// </summary>
    /// <param name="id">Customer identifier.</param>
    /// <returns>Service history records.</returns>
    [HttpGet("{id}/history")]
    public async Task<ActionResult<IEnumerable<ServiceRecordDto>>> GetHistory(int id)
    {
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == id);
        if (!customerExists) return NotFound();

        var history = await _db.ServiceRecords
            .Include(sr => sr.Vehicle)
            .Where(sr => sr.CustomerId == id)
            .OrderByDescending(sr => sr.ServiceDate)
            .Select(sr => new ServiceRecordDto
            {
                Id = sr.Id,
                Description = sr.Description,
                ServiceDate = sr.ServiceDate,
                Cost = sr.Cost,
                PartsUsed = sr.PartsUsed,
                VehicleNumber = sr.Vehicle != null ? sr.Vehicle.VehicleNumber : string.Empty
            })
            .ToListAsync();

        return history;
    }
}
