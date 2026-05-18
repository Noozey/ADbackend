using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;

namespace Backend.Application.Services;

public class VendorService : IVendorService
{
    private readonly IVendorRepository _vendorRepository;

    public VendorService(IVendorRepository vendorRepository)
    {
        _vendorRepository = vendorRepository;
    }

    public async Task<List<VendorDto>> GetAllAsync()
    {
        var vendor = await _vendorRepository.FindAllAsync();
        return vendor.Select(MapToDto).ToList();
    }

    public async Task<VendorDto?> GetByIdAsync(int id)
    {
        var vendor = await _vendorRepository.GetByIdAsync(id);
        return vendor == null ? null : MapToDto(vendor);
    }

    public async Task<VendorDto> CreateAsync(CreateVendorDto dto)
    {
        var vendor = new Vendor
        {
            Name = dto.Name,
            ContactEmail = dto.ContactEmail
        };

        _vendorRepository.Create(vendor);
        await _vendorRepository.SaveChangesAsync();
        return MapToDto(vendor);
    }

    public async Task<VendorDto> UpdateAsync(int id, CreateVendorDto dto)
    {
        var vendor = await _vendorRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Vendor not found");

        vendor.Name = dto.Name;
        vendor.ContactEmail = dto.ContactEmail;

        _vendorRepository.Update(vendor);
        await _vendorRepository.SaveChangesAsync();
        return MapToDto(vendor);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var vendor = await _vendorRepository.GetByIdAsync(id);
        if (vendor == null) return false;

        _vendorRepository.Delete(vendor);
        await _vendorRepository.SaveChangesAsync();
        return true;
    }

    private static VendorDto MapToDto(Vendor vendor)
    {
        return new VendorDto
        {
            VendorId = vendor.VendorId,
            Name = vendor.Name,
            ContactEmail = vendor.ContactEmail
        };
    }
}
