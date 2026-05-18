using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IVendorService
{
    Task<List<VendorDto>> GetAllAsync();
    Task<VendorDto?> GetByIdAsync(int id);
    Task<VendorDto> CreateAsync(CreateVendorDto dto);
    Task<VendorDto> UpdateAsync(int id, CreateVendorDto dto);
    Task<bool> DeleteAsync(int id);
}
