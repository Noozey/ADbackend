using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Backend.Application.Services;

public class CustomerHistoryService : ICustomerHistoryService
{
    private readonly ISalesInvoiceRepository _salesInvoiceRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly UserManager<User> _userManager;

    public CustomerHistoryService(
        ISalesInvoiceRepository salesInvoiceRepository,
        IAppointmentRepository appointmentRepository,
        IVehicleRepository vehicleRepository,
        UserManager<User> userManager)
    {
        _salesInvoiceRepository = salesInvoiceRepository;
        _appointmentRepository = appointmentRepository;
        _vehicleRepository = vehicleRepository;
        _userManager = userManager;
    }

    public async Task<CustomerHistoryDto> GetHistoryAsync(string customerId)
    {
        var invoices = await _salesInvoiceRepository.GetByCustomerIdWithDetailsAsync(customerId);
        var appointments = await _appointmentRepository.GetByCustomerIdAsync(customerId);

        var purchaseHistory = invoices.Select(i => new SaleInvoiceResponseDto
        {
            InvoiceId = i.InvoiceId,
            CustomerId = i.CustomerId,
            CustomerName = i.Customer?.FullName ?? "Unknown",
            StaffId = i.StaffId,
            StaffName = i.Staff?.FullName ?? "Unknown",
            SaleDate = i.SaleDate,
            DueDate = i.DueDate,
            Subtotal = i.Subtotal,
            DiscountAmount = i.DiscountAmount,
            TotalAmount = i.TotalAmount,
            PaymentStatus = i.PaymentStatus,
            Items = i.Items.Select(item => new SaleInvoiceItemResponseDto
            {
                ItemId = item.ItemId,
                PartId = item.PartId,
                PartName = item.Part?.Name ?? "Unknown",
                Quantity = item.Quantity,
                UnitPriceAtSale = item.UnitPriceAtSale
            }).ToList()
        }).ToList();

        var serviceHistory = appointments.Select(a => new AppointmentDto
        {
            AppointmentId = a.AppointmentId,
            AppointmentDate = a.AppointmentDate,
            Description = a.Description,
            Status = a.Status
        }).ToList();

        return new CustomerHistoryDto
        {
            PurchaseHistory = purchaseHistory,
            ServiceHistory = serviceHistory
        };
    }

    public async Task<CustomerOverviewDto> GetOverviewAsync(string customerId)
    {
        var user = await _userManager.FindByIdAsync(customerId);
        var vehicles = await _vehicleRepository.GetByCustomerIdAsync(customerId);
        var history = await GetHistoryAsync(customerId);

        return new CustomerOverviewDto
        {
            CustomerId = customerId,
            Name = user?.FullName ?? string.Empty,
            Email = user?.Email,
            Phone = user?.PhoneNumber,
            Address = user?.Address,
            Vehicles = vehicles.Select(v => new VehicleDto
            {
                VehicleId = v.VehicleId,
                VehicleNumber = v.VehicleNumber,
                Make = v.Make,
                Model = v.Model,
                Mileage = v.Mileage
            }).ToList(),
            History = history
        };
    }
}
