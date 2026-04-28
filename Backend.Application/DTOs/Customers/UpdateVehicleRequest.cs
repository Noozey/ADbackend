namespace Backend.Application.DTOs.Customers;

public sealed record UpdateVehicleRequest(
    int VehicleId,
    string VehicleNumber,
    string Make,
    string Model,
    int Year,
    string Color,
    string Vin,
    int Mileage);
