using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PartsController(IPartsService partsService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetAll()
    {
        var parts = await partsService.GetAllAsync();
        return Ok(parts);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> GetById(int id)
    {
        var part = await partsService.GetByIdAsync(id);
        return part == null ? NotFound() : Ok(part);
    }

    [HttpGet("public")]
    [Authorize(Policy = PolicyNames.CustomerOnly)]
    public async Task<IActionResult> GetPublic()
    {
        var parts = await partsService.GetAllAsync();
        var result = parts.Select(part => new PartPublicDto
        {
            PartId = part.PartId,
            Name = part.Name,
            Description = part.Description,
            Price = part.Price,
            StockQuantity = part.StockQuantity,
            Category = part.Category,
            PartNumber = part.PartNumber,
            ImageUrl = part.ImageUrl
        });
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var part = await partsService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = part.PartId }, part);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var part = await partsService.UpdateAsync(id, dto);
        return Ok(part);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = PolicyNames.StaffOrAdmin)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await partsService.DeleteAsync(id);
        return result ? NoContent() : NotFound();
    }
}