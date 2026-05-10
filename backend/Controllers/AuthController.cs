using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

/// <summary>
/// Authentication and role management endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, ICurrentUserService currentUserService) : ControllerBase
{
    /// <summary>
    /// Register a new user.
    /// </summary>
    /// <param name="dto">Registration details.</param>
    /// <returns>Authentication result.</returns>
    /// <response code="200">Registration succeeded.</response>
    /// <response code="400">Validation or registration failed.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await authService.RegisterAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Authenticate a user and return a JWT token.
    /// </summary>
    /// <param name="dto">Login credentials.</param>
    /// <returns>Authentication result with token.</returns>
    /// <response code="200">Login succeeded.</response>
    /// <response code="401">Invalid credentials.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await authService.LoginAsync(dto);
        return result.Success ? Ok(result) : Unauthorized(result);
    }

    /// <summary>
    /// Returns the currently authenticated user.
    /// </summary>
    /// <returns>User identity details.</returns>
    /// <response code="200">Authenticated user details.</response>
    /// <response code="401">Unauthorized.</response>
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
/// <summary>
/// Role management endpoints.
/// </summary>
public class RoleManagementController(IAuthService authService) : ControllerBase
{
    /// <summary>
    /// Assign a role to a user.
    /// </summary>
    [HttpPost("assign")]
    public async Task<IActionResult> AssignRole(Guid userId, string role)
    {
        var result = await authService.AssignRoleAsync(userId, role);
        return result ? Ok(new { message = "Role assigned successfully" }) : BadRequest(new { message = "Failed to assign role" });
    }

    /// <summary>
    /// Get roles for a specific user.
    /// </summary>
    [HttpGet("users/{userId}/roles")]
    public async Task<IActionResult> GetUserRoles(Guid userId)
    {
        var roles = await authService.GetUserRolesAsync(userId);
        return Ok(roles);
    }
}