using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;
    private readonly ILogger<AppointmentService> _logger;

    public AppointmentService(IAppointmentRepository repository, ILogger<AppointmentService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<AppointmentResponseDto> BookAsync(string customerId, BookAppointmentDto dto)
    {
        var appointment = new Appointment
        {
            CustomerId = customerId,
            VehicleId = dto.VehicleId,
            AppointmentDate = DateTime.SpecifyKind(dto.AppointmentDate, DateTimeKind.Utc),
            Description = dto.Description,
            Status = "Pending"
        };

        _repository.Create(appointment);
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Appointment {AppointmentId} booked for customer {CustomerId}", appointment.AppointmentId, customerId);

        return MapAppointment(appointment);
    }

    public async Task<List<AppointmentResponseDto>> GetByCustomerAsync(string customerId)
    {
        var appointments = await _repository.GetByCustomerIdAsync(customerId);
        return appointments.Select(MapAppointment).ToList();
    }

    public async Task<List<AppointmentResponseDto>> GetAllAsync()
    {
        var appointments = await _repository.GetAllWithDetailsAsync();
        return appointments.Select(a => new AppointmentResponseDto
        {
            AppointmentId = a.AppointmentId,
            CustomerId = a.CustomerId,
            CustomerName = a.Customer?.FullName ?? "Unknown",
            VehicleId = a.VehicleId,
            VehicleNumber = a.Vehicle?.VehicleNumber ?? "",
            AppointmentDate = a.AppointmentDate.ToString("o"),
            Description = a.Description,
            Status = a.Status,
            CreatedAt = a.CreatedAt.ToString("o")
        }).ToList();
    }

    public async Task<AppointmentResponseDto> UpdateStatusAsync(int id, UpdateAppointmentStatusDto dto)
    {
        var appointment = await _repository.GetByIdWithDetailsAsync(id)
            ?? throw new KeyNotFoundException($"Appointment {id} not found");

        appointment.Status = dto.Status;
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Appointment {AppointmentId} status updated to {Status}", id, dto.Status);

        return new AppointmentResponseDto
        {
            AppointmentId = appointment.AppointmentId,
            CustomerId = appointment.CustomerId,
            CustomerName = appointment.Customer?.FullName ?? "Unknown",
            VehicleId = appointment.VehicleId,
            VehicleNumber = appointment.Vehicle?.VehicleNumber ?? "",
            AppointmentDate = appointment.AppointmentDate.ToString("o"),
            Description = appointment.Description,
            Status = appointment.Status,
            CreatedAt = appointment.CreatedAt.ToString("o")
        };
    }

    public async Task CancelAsync(int id, string customerId)
    {
        var appointment = await _repository.GetByIdWithDetailsAsync(id);
        if (appointment == null || appointment.CustomerId != customerId)
            return;

        appointment.Status = "Cancelled";
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Appointment {AppointmentId} cancelled by customer {CustomerId}", id, customerId);
    }

    private static AppointmentResponseDto MapAppointment(Appointment a) => new()
    {
        AppointmentId = a.AppointmentId,
        CustomerId = a.CustomerId,
        CustomerName = a.Customer?.FullName ?? "",
        VehicleId = a.VehicleId,
        VehicleNumber = a.Vehicle?.VehicleNumber ?? "",
        AppointmentDate = a.AppointmentDate.ToString("o"),
        Description = a.Description,
        Status = a.Status,
        CreatedAt = a.CreatedAt.ToString("o")
    };
}
