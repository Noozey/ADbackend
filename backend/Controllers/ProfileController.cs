using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController(
    IProfileService profileService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var result = await profileService.GetProfileAsync(currentUserService.UserId!);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPatch("name")]
    public async Task<IActionResult> UpdateName([FromBody] UpdateNameDto dto)
    {
        var result = await profileService.UpdateNameAsync(currentUserService.UserId!, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("email")]
    public async Task<IActionResult> UpdateEmail([FromBody] UpdateEmailDto dto)
    {
        var result = await profileService.UpdateEmailAsync(currentUserService.UserId!, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("password")]
    public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordDto dto)
    {
        var result = await profileService.UpdatePasswordAsync(currentUserService.UserId!, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("phone")]
    public async Task<IActionResult> UpdatePhone([FromBody] UpdatePhoneDto dto)
    {
        var result = await profileService.UpdatePhoneAsync(currentUserService.UserId!, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}