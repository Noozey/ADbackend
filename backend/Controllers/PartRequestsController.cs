using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PartRequestsController(
    IPartRequestService partRequestService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<ActionResult<PartRequestResponseDto>> Submit([FromBody] SubmitPartRequestDto dto)
    {
        var result = await partRequestService.SubmitAsync(currentUser.UserId!, dto);
        return CreatedAtAction(nameof(GetMine), null, result);
    }

    [HttpGet("mine")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<ActionResult<List<PartRequestResponseDto>>> GetMine()
    {
        return Ok(await partRequestService.GetByCustomerAsync(currentUser.UserId!));
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<ActionResult<List<PartRequestResponseDto>>> GetAll([FromQuery] string? status = null)
    {
        return Ok(await partRequestService.GetAllAsync(status));
    }

    [HttpPut("{id}/status")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<ActionResult<PartRequestResponseDto>> UpdateStatus(int id, [FromBody] UpdatePartRequestStatusDto dto)
    {
        try
        {
            var result = await partRequestService.UpdateStatusAsync(id, dto);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id}/approve")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<ActionResult<PartRequestResponseDto>> Approve(int id)
    {
        try
        {
            var result = await partRequestService.UpdateStatusAsync(id, new UpdatePartRequestStatusDto { Status = "Approved" });
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id}/reject")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<ActionResult<PartRequestResponseDto>> Reject(int id)
    {
        try
        {
            var result = await partRequestService.UpdateStatusAsync(id, new UpdatePartRequestStatusDto { Status = "Rejected" });
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
