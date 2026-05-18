using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface IVehicleRepository : IRepositoryBase<Vehicle>
{
    Task<List<Vehicle>> GetByCustomerIdAsync(string customerId);
}
