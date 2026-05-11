using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.StaffOrAdmin)]
public class PartsController(IPartsService partsService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var parts = await partsService.GetAllAsync();
        return Ok(parts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var part = await partsService.GetByIdAsync(id);
        return part == null ? NotFound() : Ok(part);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var part = await partsService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = part.PartId }, part);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var part = await partsService.UpdateAsync(id, dto);
        return Ok(part);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await partsService.DeleteAsync(id);
        return result ? NoContent() : NotFound();
    }
}