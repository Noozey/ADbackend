using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.AdminOnly)]
public class RoleManagementController : ControllerBase
{
    private readonly IAuthService _authService;

    public RoleManagementController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignRole(Guid userId, string role)
    {
        var result = await _authService.AssignRoleAsync(userId, role);
        return result ? Ok(new { message = "Role assigned successfully" }) : BadRequest(new { message = "Failed to assign role" });
    }

    [HttpGet("users/{userId}/roles")]
    public async Task<IActionResult> GetUserRoles(Guid userId)
    {
        var roles = await _authService.GetUserRolesAsync(userId);
        return Ok(roles);
    }
}
