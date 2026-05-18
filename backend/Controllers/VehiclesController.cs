using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.StaffOrAdmin)]
public class VehiclesController(IVehicleRepository vehicleRepository) : ControllerBase
{
    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetByCustomerId(string customerId)
    {
        var vehicles = await vehicleRepository.GetByCustomerIdAsync(customerId);
        var result = vehicles.Select(v => new VehicleDto
        {
            VehicleId = v.VehicleId,
            VehicleNumber = v.VehicleNumber,
            Make = v.Make,
            Model = v.Model,
            Mileage = v.Mileage
        });
        return Ok(result);
    }

    [HttpPost("customer/{customerId}")]
    public async Task<IActionResult> Create(string customerId, [FromBody] VehicleDto dto)
    {
        var vehicle = new Vehicle
        {
            CustomerId = customerId,
            VehicleNumber = dto.VehicleNumber,
            Make = dto.Make,
            Model = dto.Model,
            Mileage = dto.Mileage
        };

        vehicleRepository.Create(vehicle);
        await vehicleRepository.SaveChangesAsync();

        dto.VehicleId = vehicle.VehicleId;
        return CreatedAtAction(nameof(GetByCustomerId), new { customerId }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] VehicleDto dto)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(id);
        if (vehicle == null) return NotFound();

        vehicle.VehicleNumber = dto.VehicleNumber;
        vehicle.Make = dto.Make;
        vehicle.Model = dto.Model;
        vehicle.Mileage = dto.Mileage;

        vehicleRepository.Update(vehicle);
        await vehicleRepository.SaveChangesAsync();

        dto.VehicleId = vehicle.VehicleId;
        return Ok(dto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(id);
        if (vehicle == null) return NotFound();

        vehicleRepository.Delete(vehicle);
        await vehicleRepository.SaveChangesAsync();
        return NoContent();
    }
}
