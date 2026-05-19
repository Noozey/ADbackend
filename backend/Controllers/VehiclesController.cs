using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController(
    IVehicleService vehicleService,
    IVehicleRepository vehicleRepository,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<ActionResult<VehicleDto>> Create([FromBody] CreateVehicleDto dto)
    {
        var result = await vehicleService.AddAsync(currentUser.UserId!, dto);
        return CreatedAtAction(nameof(GetMine), null, result);
    }

    [HttpGet("mine")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<ActionResult<List<VehicleDto>>> GetMine()
    {
        return Ok(await vehicleService.GetByCustomerAsync(currentUser.UserId!));
    }

    [HttpDelete("mine/{id}")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<IActionResult> DeleteMine(int id)
    {
        await vehicleService.DeleteAsync(id, currentUser.UserId!);
        return NoContent();
    }

    [HttpGet("customer/{customerId}")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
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
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> CreateForCustomer(string customerId, [FromBody] VehicleDto dto)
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
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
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
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(id);
        if (vehicle == null) return NotFound();

        vehicleRepository.Delete(vehicle);
        await vehicleRepository.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<IActionResult> GetMyVehicles()
    {
        var customerId = currentUser.UserId;
        if (string.IsNullOrWhiteSpace(customerId)) return Unauthorized();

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

    [HttpPost("me")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<IActionResult> AddMyVehicle([FromBody] VehicleDto dto)
    {
        var customerId = currentUser.UserId;
        if (string.IsNullOrWhiteSpace(customerId)) return Unauthorized();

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
        return CreatedAtAction(nameof(GetMyVehicles), dto);
    }
}
