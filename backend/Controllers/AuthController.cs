using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, ICurrentUserService currentUserService) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await authService.RegisterAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await authService.LoginAsync(dto);
        return result.Success ? Ok(result) : Unauthorized(result);
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {
        return Ok(new
        {
            UserId = currentUserService.UserId,
            Email = currentUserService.Email,
            IsAuthenticated = currentUserService.IsAuthenticated
        });
    }
}

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.AdminOnly)]
public class RoleManagementController(IAuthService authService) : ControllerBase
{
    [HttpPost("assign")]
    public async Task<IActionResult> AssignRole(Guid userId, string role)
    {
        var result = await authService.AssignRoleAsync(userId, role);
        return result ? Ok(new { message = "Role assigned successfully" }) : BadRequest(new { message = "Failed to assign role" });
    }

    [HttpGet("users/{userId}/roles")]
    public async Task<IActionResult> GetUserRoles(Guid userId)
    {
        var roles = await authService.GetUserRolesAsync(userId);
        return Ok(roles);
    }
}