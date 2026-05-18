using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(
    IAppointmentService appointmentService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<ActionResult<AppointmentResponseDto>> Book([FromBody] BookAppointmentDto dto)
    {
        var result = await appointmentService.BookAsync(currentUser.UserId!, dto);
        return CreatedAtAction(nameof(GetMine), null, result);
    }

    [HttpGet("mine")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<ActionResult<List<AppointmentResponseDto>>> GetMine()
    {
        return Ok(await appointmentService.GetByCustomerAsync(currentUser.UserId!));
    }

    [HttpPut("{id}/cancel")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<IActionResult> Cancel(int id)
    {
        await appointmentService.CancelAsync(id, currentUser.UserId!);
        return NoContent();
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<ActionResult<List<AppointmentResponseDto>>> GetAll()
    {
        return Ok(await appointmentService.GetAllAsync());
    }

    [HttpPut("{id}/status")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<ActionResult<AppointmentResponseDto>> UpdateStatus(int id, [FromBody] UpdateAppointmentStatusDto dto)
    {
        try
        {
            var result = await appointmentService.UpdateStatusAsync(id, dto);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
