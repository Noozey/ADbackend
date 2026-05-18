using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.CustomerOnly)]
public class VehiclesController(IVehicleService vehicleService, ICurrentUserService currentUser) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<VehicleResponseDto>> Create([FromBody] CreateVehicleDto dto)
    {
        var result = await vehicleService.AddAsync(currentUser.UserId!, dto);
        return CreatedAtAction(nameof(GetMine), null, result);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<VehicleResponseDto>>> GetMine()
    {
        return Ok(await vehicleService.GetByCustomerAsync(currentUser.UserId!));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await vehicleService.DeleteAsync(id, currentUser.UserId!);
        return NoContent();
    }
}
