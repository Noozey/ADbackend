using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;

namespace Backend.Application.Services;

public class VendorService(IVendorRepository repo) : IVendorService
{
    public async Task<IEnumerable<VendorDto>> GetAllAsync() =>
        (await repo.GetAllAsync()).Select(ToDto);

    public async Task<VendorDto?> GetByIdAsync(int id) =>
        (await repo.GetByIdAsync(id)) is { } v ? ToDto(v) : null;

    public async Task<VendorDto> CreateAsync(CreateVendorDto dto)
    {
        var vendor = new Vendor { Name = dto.Name, ContactEmail = dto.ContactEmail };
        return ToDto(await repo.CreateAsync(vendor));
    }

    public async Task<VendorDto?> UpdateAsync(int id, UpdateVendorDto dto)
    {
        var vendor = new Vendor { Name = dto.Name, ContactEmail = dto.ContactEmail };
        var updated = await repo.UpdateAsync(id, vendor);
        return updated is null ? null : ToDto(updated);
    }

    public Task<bool> DeleteAsync(int id) => repo.DeleteAsync(id);

    private static VendorDto ToDto(Vendor v) => new VendorDto { VendorId = v.VendorId, Name = v.Name, ContactEmail = v.ContactEmail };
}