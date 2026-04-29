using Backend.Application.Common;
using Backend.Application.DTOs.Customers;
using Backend.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICustomerManagementService customerManagementService;

    public CustomersController(ICustomerManagementService customerManagementService)
    {
        this.customerManagementService = customerManagementService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<CustomerResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<CustomerResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var customers = await customerManagementService.GetAllCustomersAsync(cancellationToken);
        return Ok(customers);
    }

    [HttpGet("{customerId:int}")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> GetById(int customerId, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await customerManagementService.GetCustomerByIdAsync(customerId, cancellationToken);
            return Ok(customer);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost("staff-registration")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> RegisterByStaff(
        RegisterCustomerByStaffRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var customer = await customerManagementService.RegisterCustomerByStaffAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { customerId = customer.UserId }, customer);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost("self-register")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> SelfRegister(
        SelfRegisterCustomerRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var customer = await customerManagementService.SelfRegisterAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { customerId = customer.UserId }, customer);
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

    [HttpPut("{customerId:int}/profile")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> UpdateProfile(
        int customerId,
        UpdateCustomerProfileRequest request,
        CancellationToken cancellationToken)
    {
        if (customerId != request.CustomerId)
        {
            return BadRequest("The customer ID in the route must match the customer ID in the request body.");
        }

        try
        {
            var customer = await customerManagementService.UpdateCustomerProfileAsync(request, cancellationToken);
            return Ok(customer);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost("{customerId:int}/vehicles")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> AddVehicle(
        int customerId,
        AddVehicleRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var customer = await customerManagementService.AddVehicleAsync(customerId, request, cancellationToken);
            return Ok(customer);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPut("{customerId:int}/vehicles/{vehicleId:int}")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> UpdateVehicle(
        int customerId,
        int vehicleId,
        UpdateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        if (vehicleId != request.VehicleId)
        {
            return BadRequest("The vehicle ID in the route must match the vehicle ID in the request body.");
        }

        try
        {
            var customer = await customerManagementService.UpdateVehicleAsync(customerId, request, cancellationToken);
            return Ok(customer);
        }
        catch (ValidationException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpDelete("{customerId:int}/vehicles/{vehicleId:int}")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> RemoveVehicle(
        int customerId,
        int vehicleId,
        CancellationToken cancellationToken)
    {
        try
        {
            var customer = await customerManagementService.RemoveVehicleAsync(customerId, vehicleId, cancellationToken);
            return Ok(customer);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}
