using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController(
    IReviewService reviewService,
    ICurrentUserService currentUser) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<ActionResult<ReviewResponseDto>> Create([FromBody] CreateReviewDto dto)
    {
        var result = await reviewService.CreateAsync(currentUser.UserId!, dto);
        return CreatedAtAction(nameof(GetMine), null, result);
    }

    [HttpGet("mine")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<ActionResult<List<ReviewResponseDto>>> GetMine()
    {
        return Ok(await reviewService.GetByCustomerAsync(currentUser.UserId!));
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<ActionResult<List<ReviewResponseDto>>> GetAll()
    {
        return Ok(await reviewService.GetAllAsync());
    }
}
