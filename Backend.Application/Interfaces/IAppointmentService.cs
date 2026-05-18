using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentResponseDto> BookAsync(string customerId, BookAppointmentDto dto);
    Task<List<AppointmentResponseDto>> GetByCustomerAsync(string customerId);
    Task<List<AppointmentResponseDto>> GetAllAsync();
    Task<AppointmentResponseDto> UpdateStatusAsync(int id, UpdateAppointmentStatusDto dto);
    Task CancelAsync(int id, string customerId);
}
