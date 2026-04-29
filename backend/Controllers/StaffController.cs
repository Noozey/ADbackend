using Backend.Application.Common;
using Backend.Application.DTOs.Staff;
using Backend.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StaffController : ControllerBase
{
    private readonly IStaffManagementService staffManagementService;

    public StaffController(IStaffManagementService staffManagementService)
    {
        this.staffManagementService = staffManagementService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<StaffResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<StaffResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var staffMembers = await staffManagementService.GetAllStaffAsync(cancellationToken);
        return Ok(staffMembers);
    }

    [HttpGet("{staffId:int}")]
    [ProducesResponseType(typeof(StaffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffResponse>> GetById(int staffId, CancellationToken cancellationToken)
    {
        try
        {
            var staffMember = await staffManagementService.GetStaffByIdAsync(staffId, cancellationToken);
            return Ok(staffMember);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(StaffResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StaffResponse>> Register(
        RegisterStaffRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var staffMember = await staffManagementService.RegisterStaffAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { staffId = staffMember.UserId }, staffMember);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpPut("{staffId:int}/role")]
    [ProducesResponseType(typeof(StaffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StaffResponse>> UpdateRole(
        int staffId,
        UpdateStaffRoleRequest request,
        CancellationToken cancellationToken)
    {
        if (staffId != request.StaffId)
        {
            return BadRequest("The staff ID in the route must match the staff ID in the request body.");
        }

        try
        {
            var staffMember = await staffManagementService.UpdateStaffRoleAsync(request, cancellationToken);
            return Ok(staffMember);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}
