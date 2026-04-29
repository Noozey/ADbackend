using Backend.Application.Common;
using Backend.Application.DTOs.Vendors;
using Backend.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class VendorsController : ControllerBase
{
    private readonly IVendorManagementService vendorManagementService;

    public VendorsController(IVendorManagementService vendorManagementService)
    {
        this.vendorManagementService = vendorManagementService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<VendorResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<VendorResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var vendors = await vendorManagementService.GetAllVendorsAsync(cancellationToken);
        return Ok(vendors);
    }

    [HttpGet("{vendorId:int}")]
    [ProducesResponseType(typeof(VendorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VendorResponse>> GetById(int vendorId, CancellationToken cancellationToken)
    {
        try
        {
            var vendor = await vendorManagementService.GetVendorByIdAsync(vendorId, cancellationToken);
            return Ok(vendor);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(VendorResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VendorResponse>> Create(
        CreateVendorRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var vendor = await vendorManagementService.CreateVendorAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { vendorId = vendor.VendorId }, vendor);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut("{vendorId:int}")]
    [ProducesResponseType(typeof(VendorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VendorResponse>> Update(
        int vendorId,
        UpdateVendorRequest request,
        CancellationToken cancellationToken)
    {
        if (vendorId != request.VendorId)
        {
            return BadRequest("The vendor ID in the route must match the vendor ID in the request body.");
        }

        try
        {
            var vendor = await vendorManagementService.UpdateVendorAsync(request, cancellationToken);
            return Ok(vendor);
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

    [HttpDelete("{vendorId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int vendorId, CancellationToken cancellationToken)
    {
        try
        {
            await vendorManagementService.DeleteVendorAsync(vendorId, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}
