using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

/// <summary>
/// Admin part management endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.AdminOnly)]
public class PartsController(IPartsService partsService) : ControllerBase
{
    /// <summary>
    /// Gets all parts.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var parts = await partsService.GetAllAsync();
        return Ok(parts);
    }

    /// <summary>
    /// Gets a part by id.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var part = await partsService.GetByIdAsync(id);
        return part == null ? NotFound() : Ok(part);
    }

    /// <summary>
    /// Creates a new part.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var part = await partsService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = part.PartId }, part);
    }

    /// <summary>
    /// Updates an existing part.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var part = await partsService.UpdateAsync(id, dto);
        return Ok(part);
    }

    /// <summary>
    /// Deletes a part.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await partsService.DeleteAsync(id);
        return result ? NoContent() : NotFound();
    }
}