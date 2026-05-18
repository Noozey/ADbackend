using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface IAppointmentRepository : IRepositoryBase<Appointment>
{
    Task<List<Appointment>> GetByCustomerIdAsync(string customerId);
    Task<List<Appointment>> GetAllWithDetailsAsync();
    Task<Appointment?> GetByIdWithDetailsAsync(int id);
}
