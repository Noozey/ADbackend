using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface ICustomerRepository
{
    Task<Vehicle> AddVehicleAsync(Vehicle vehicle);
    Task<List<Vehicle>> GetVehiclesByCustomerAsync(string customerId);
    Task<Vehicle?> GetVehicleByIdAsync(int id);
    void DeleteVehicle(Vehicle vehicle);

    Task<Appointment> AddAppointmentAsync(Appointment appointment);
    Task<List<Appointment>> GetAppointmentsByCustomerAsync(string customerId);
    Task<List<Appointment>> GetAllAppointmentsAsync();
    Task<Appointment?> GetAppointmentByIdAsync(int id);

    Task<Review> AddReviewAsync(Review review);
    Task<List<Review>> GetReviewsByCustomerAsync(string customerId);
    Task<List<Review>> GetAllReviewsAsync();

    Task<PartRequest> AddPartRequestAsync(PartRequest request);
    Task<List<PartRequest>> GetPartRequestsByCustomerAsync(string customerId);
    Task<List<PartRequest>> GetAllPartRequestsAsync();
    Task<PartRequest?> GetPartRequestByIdAsync(int id);

    Task SaveChangesAsync();
}
