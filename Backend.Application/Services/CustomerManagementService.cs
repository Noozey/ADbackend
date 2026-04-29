using Backend.Application.Common;
using Backend.Application.DTOs.Customers;
using Backend.Application.Interfaces.Persistence;
using Backend.Application.Interfaces.Security;
using Backend.Application.Interfaces.Services;
using Backend.Domain.Entities;
using Backend.Domain.Enums;

namespace Backend.Application.Services;

public sealed class CustomerManagementService : ICustomerManagementService
{
    private readonly IUserRepository userRepository;
    private readonly IPasswordHasher passwordHasher;

    public CustomerManagementService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        this.userRepository = userRepository;
        this.passwordHasher = passwordHasher;
    }

    public async Task<CustomerResponse> RegisterCustomerByStaffAsync(
        RegisterCustomerByStaffRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCustomerProfile(request.Name, request.Email, request.Phone);
        ValidateVehicles(request.Vehicles);

        var staffUser = await userRepository.GetByIdAsync(request.StaffId, cancellationToken)
            ?? throw new NotFoundException("Staff member not found.");

        if (staffUser.Role == UserRole.Customer)
        {
            throw new ValidationException("Only staff accounts can register customers.");
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        await EnsureCustomerEmailAvailableAsync(normalizedEmail, cancellationToken);
        await EnsureVehicleNumbersAvailableAsync(request.Vehicles, cancellationToken);

        var customer = new User
        {
            Name = request.Name.Trim(),
            Email = normalizedEmail,
            Phone = request.Phone.Trim(),
            Address = request.Address.Trim(),
            Role = UserRole.Customer,
            RegistrationSource = RegistrationSource.Staff,
            RegisteredByStaffId = staffUser.UserId,
            Vehicles = request.Vehicles.Select(MapVehicle).ToList()
        };

        await userRepository.AddAsync(customer, cancellationToken);
        return MapCustomer(customer);
    }

    public async Task<CustomerResponse> SelfRegisterAsync(
        SelfRegisterCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCustomerProfile(request.Name, request.Email, request.Phone);
        ValidateRequired(request.Password, "Password is required.");
        ValidateVehicles(request.Vehicles);

        var normalizedEmail = NormalizeEmail(request.Email);
        await EnsureCustomerEmailAvailableAsync(normalizedEmail, cancellationToken);
        await EnsureVehicleNumbersAvailableAsync(request.Vehicles, cancellationToken);

        var hashResult = passwordHasher.HashPassword(request.Password.Trim());
        var customer = new User
        {
            Name = request.Name.Trim(),
            Email = normalizedEmail,
            Phone = request.Phone.Trim(),
            Address = request.Address.Trim(),
            PasswordHash = hashResult.Hash,
            PasswordSalt = hashResult.Salt,
            Role = UserRole.Customer,
            RegistrationSource = RegistrationSource.SelfService,
            Vehicles = request.Vehicles.Select(MapVehicle).ToList()
        };

        await userRepository.AddAsync(customer, cancellationToken);
        return MapCustomer(customer);
    }

    public async Task<CustomerResponse> UpdateCustomerProfileAsync(
        UpdateCustomerProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCustomerProfile(request.Name, request.Email, request.Phone);

        var customer = await userRepository.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new NotFoundException("Customer not found.");

        EnsureCustomer(customer);

        var normalizedEmail = NormalizeEmail(request.Email);
        if (!string.Equals(customer.Email, normalizedEmail, StringComparison.Ordinal))
        {
            await EnsureCustomerEmailAvailableAsync(normalizedEmail, cancellationToken);
        }

        customer.Name = request.Name.Trim();
        customer.Email = normalizedEmail;
        customer.Phone = request.Phone.Trim();
        customer.Address = request.Address.Trim();

        await userRepository.UpdateAsync(customer, cancellationToken);
        return MapCustomer(customer);
    }

    public async Task<CustomerResponse> AddVehicleAsync(
        int customerId,
        AddVehicleRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateVehicle(request);

        var customer = await userRepository.GetByIdAsync(customerId, cancellationToken)
            ?? throw new NotFoundException("Customer not found.");

        EnsureCustomer(customer);

        var normalizedVehicleNumber = NormalizeVehicleNumber(request.VehicleNumber);
        if (await userRepository.ExistsVehicleNumberAsync(normalizedVehicleNumber, null, cancellationToken))
        {
            throw new ConflictException($"A vehicle with the number '{normalizedVehicleNumber}' already exists.");
        }

        customer.Vehicles.Add(MapVehicle(request));
        await userRepository.UpdateAsync(customer, cancellationToken);
        return MapCustomer(customer);
    }

    public async Task<CustomerResponse> UpdateVehicleAsync(
        int customerId,
        UpdateVehicleRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateVehicle(new AddVehicleRequest(
            request.VehicleNumber,
            request.Make,
            request.Model,
            request.Year,
            request.Color,
            request.Vin,
            request.Mileage));

        var customer = await userRepository.GetByIdAsync(customerId, cancellationToken)
            ?? throw new NotFoundException("Customer not found.");

        EnsureCustomer(customer);

        var vehicle = customer.Vehicles.FirstOrDefault(item => item.VehicleId == request.VehicleId)
            ?? throw new NotFoundException("Vehicle not found.");

        var normalizedVehicleNumber = NormalizeVehicleNumber(request.VehicleNumber);
        if (await userRepository.ExistsVehicleNumberAsync(normalizedVehicleNumber, request.VehicleId, cancellationToken))
        {
            throw new ConflictException($"A vehicle with the number '{normalizedVehicleNumber}' already exists.");
        }

        vehicle.VehicleNumber = normalizedVehicleNumber;
        vehicle.Make = request.Make.Trim();
        vehicle.Model = request.Model.Trim();
        vehicle.Year = request.Year;
        vehicle.Color = request.Color.Trim();
        vehicle.Vin = request.Vin.Trim().ToUpperInvariant();
        vehicle.Mileage = request.Mileage;

        await userRepository.UpdateAsync(customer, cancellationToken);
        return MapCustomer(customer);
    }

    public async Task<CustomerResponse> RemoveVehicleAsync(
        int customerId,
        int vehicleId,
        CancellationToken cancellationToken = default)
    {
        var customer = await userRepository.GetByIdAsync(customerId, cancellationToken)
            ?? throw new NotFoundException("Customer not found.");

        EnsureCustomer(customer);

        var vehicle = customer.Vehicles.FirstOrDefault(item => item.VehicleId == vehicleId)
            ?? throw new NotFoundException("Vehicle not found.");

        customer.Vehicles.Remove(vehicle);
        await userRepository.UpdateAsync(customer, cancellationToken);
        return MapCustomer(customer);
    }

    public async Task<IReadOnlyCollection<CustomerResponse>> GetAllCustomersAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return users
            .Where(user => user.Role == UserRole.Customer)
            .OrderBy(user => user.Name)
            .Select(MapCustomer)
            .ToList();
    }

    public async Task<CustomerResponse> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default)
    {
        var customer = await userRepository.GetByIdAsync(customerId, cancellationToken)
            ?? throw new NotFoundException("Customer not found.");

        EnsureCustomer(customer);
        return MapCustomer(customer);
    }

    private async Task EnsureCustomerEmailAvailableAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        var existingUser = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingUser is not null)
        {
            throw new ConflictException("A user with this email already exists.");
        }
    }

    private async Task EnsureVehicleNumbersAvailableAsync(
        IEnumerable<AddVehicleRequest> vehicles,
        CancellationToken cancellationToken)
    {
        var seenVehicleNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var vehicle in vehicles)
        {
            ValidateVehicle(vehicle);
            var normalizedVehicleNumber = NormalizeVehicleNumber(vehicle.VehicleNumber);

            if (!seenVehicleNumbers.Add(normalizedVehicleNumber))
            {
                throw new ValidationException("Duplicate vehicle numbers were provided.");
            }

            if (await userRepository.ExistsVehicleNumberAsync(normalizedVehicleNumber, null, cancellationToken))
            {
                throw new ConflictException($"A vehicle with the number '{normalizedVehicleNumber}' already exists.");
            }
        }
    }

    private static CustomerResponse MapCustomer(User user) =>
        new(
            user.UserId,
            user.Name,
            user.Email,
            user.Phone,
            user.Address,
            user.RegistrationSource,
            user.RegisteredByStaffId,
            !string.IsNullOrWhiteSpace(user.PasswordHash),
            user.RegisteredAt,
            user.Vehicles
                .OrderBy(vehicle => vehicle.VehicleNumber)
                .Select(vehicle => new VehicleResponse(
                    vehicle.VehicleId,
                    vehicle.VehicleNumber,
                    vehicle.Make,
                    vehicle.Model,
                    vehicle.Year,
                    vehicle.Color,
                    vehicle.Vin,
                    vehicle.Mileage))
                .ToList());

    private static Vehicle MapVehicle(AddVehicleRequest request) =>
        new()
        {
            VehicleNumber = NormalizeVehicleNumber(request.VehicleNumber),
            Make = request.Make.Trim(),
            Model = request.Model.Trim(),
            Year = request.Year,
            Color = request.Color.Trim(),
            Vin = request.Vin.Trim().ToUpperInvariant(),
            Mileage = request.Mileage
        };

    private static void EnsureCustomer(User user)
    {
        if (user.Role != UserRole.Customer)
        {
            throw new NotFoundException("Customer not found.");
        }
    }

    private static void ValidateCustomerProfile(string name, string email, string phone)
    {
        ValidateRequired(name, "Customer name is required.");
        ValidateRequired(email, "Customer email is required.");
        ValidateRequired(phone, "Customer phone number is required.");
    }

    private static void ValidateVehicles(IReadOnlyCollection<AddVehicleRequest> vehicles)
    {
        if (vehicles.Count == 0)
        {
            throw new ValidationException("At least one vehicle is required.");
        }
    }

    private static void ValidateVehicle(AddVehicleRequest request)
    {
        ValidateRequired(request.VehicleNumber, "Vehicle number is required.");
        ValidateRequired(request.Make, "Vehicle make is required.");
        ValidateRequired(request.Model, "Vehicle model is required.");
        if (request.Year < 1900 || request.Year > DateTime.UtcNow.Year + 1)
        {
            throw new ValidationException("Vehicle year is out of range.");
        }

        if (request.Mileage < 0)
        {
            throw new ValidationException("Mileage cannot be negative.");
        }
    }

    private static string NormalizeEmail(string email)
    {
        ValidateRequired(email, "Email is required.");
        return email.Trim().ToLowerInvariant();
    }

    private static string NormalizeVehicleNumber(string vehicleNumber)
    {
        ValidateRequired(vehicleNumber, "Vehicle number is required.");
        return vehicleNumber.Trim().ToUpperInvariant();
    }

    private static void ValidateRequired(string value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException(message);
        }
    }
}
