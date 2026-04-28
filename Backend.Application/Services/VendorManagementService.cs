using Backend.Application.Common;
using Backend.Application.DTOs.Vendors;
using Backend.Application.Interfaces.Persistence;
using Backend.Application.Interfaces.Services;
using Backend.Domain.Entities;

namespace Backend.Application.Services;

public sealed class VendorManagementService : IVendorManagementService
{
    private readonly IVendorRepository vendorRepository;

    public VendorManagementService(IVendorRepository vendorRepository)
    {
        this.vendorRepository = vendorRepository;
    }

    public async Task<VendorResponse> CreateVendorAsync(
        CreateVendorRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateVendor(request.Name, request.ContactPerson, request.ContactEmail, request.PhoneNumber);

        var vendor = new Vendor
        {
            Name = request.Name.Trim(),
            ContactPerson = request.ContactPerson.Trim(),
            ContactEmail = request.ContactEmail.Trim().ToLowerInvariant(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Address = request.Address.Trim(),
            Notes = request.Notes.Trim(),
            IsActive = request.IsActive
        };

        await vendorRepository.AddAsync(vendor, cancellationToken);
        return Map(vendor);
    }

    public async Task<VendorResponse> UpdateVendorAsync(
        UpdateVendorRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateVendor(request.Name, request.ContactPerson, request.ContactEmail, request.PhoneNumber);

        var vendor = await vendorRepository.GetByIdAsync(request.VendorId, cancellationToken)
            ?? throw new NotFoundException("Vendor not found.");

        vendor.Name = request.Name.Trim();
        vendor.ContactPerson = request.ContactPerson.Trim();
        vendor.ContactEmail = request.ContactEmail.Trim().ToLowerInvariant();
        vendor.PhoneNumber = request.PhoneNumber.Trim();
        vendor.Address = request.Address.Trim();
        vendor.Notes = request.Notes.Trim();
        vendor.IsActive = request.IsActive;

        await vendorRepository.UpdateAsync(vendor, cancellationToken);
        return Map(vendor);
    }

    public async Task<IReadOnlyCollection<VendorResponse>> GetAllVendorsAsync(CancellationToken cancellationToken = default)
    {
        var vendors = await vendorRepository.GetAllAsync(cancellationToken);
        return vendors.Select(Map).ToList();
    }

    public async Task<VendorResponse> GetVendorByIdAsync(int vendorId, CancellationToken cancellationToken = default)
    {
        var vendor = await vendorRepository.GetByIdAsync(vendorId, cancellationToken)
            ?? throw new NotFoundException("Vendor not found.");

        return Map(vendor);
    }

    public async Task DeleteVendorAsync(int vendorId, CancellationToken cancellationToken = default)
    {
        var vendor = await vendorRepository.GetByIdAsync(vendorId, cancellationToken)
            ?? throw new NotFoundException("Vendor not found.");

        await vendorRepository.DeleteAsync(vendor, cancellationToken);
    }

    private static VendorResponse Map(Vendor vendor) =>
        new(
            vendor.VendorId,
            vendor.Name,
            vendor.ContactPerson,
            vendor.ContactEmail,
            vendor.PhoneNumber,
            vendor.Address,
            vendor.Notes,
            vendor.IsActive);

    private static void ValidateVendor(
        string name,
        string contactPerson,
        string contactEmail,
        string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("Vendor name is required.");
        }

        if (string.IsNullOrWhiteSpace(contactPerson))
        {
            throw new ValidationException("Contact person is required.");
        }

        if (string.IsNullOrWhiteSpace(contactEmail))
        {
            throw new ValidationException("Vendor email is required.");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new ValidationException("Vendor phone number is required.");
        }
    }
}
