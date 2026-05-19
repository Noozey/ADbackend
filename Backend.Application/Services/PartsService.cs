using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Application.Exceptions;
using Backend.Domain.Entities;

namespace Backend.Application.Services;

public class PartsService : IPartsService
{
    private readonly IPartsRepository _partsRepository;

    public PartsService(IPartsRepository partsRepository)
    {
        _partsRepository = partsRepository;
    }

    public async Task<List<Part>> GetAllAsync()
    {
        return await _partsRepository.FindAllAsync();
    }

    public async Task<Part?> GetByIdAsync(int id)
    {
        return await _partsRepository.GetByIdAsync(id);
    }

    public async Task<Part> CreateAsync(CreateProductDto dto)
    {
        var part = new Part
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            Category = dto.Category,
            PartNumber = dto.PartNumber,
            ImageUrl = dto.ImageUrl,
            CreatedAt = DateTime.UtcNow
        };

        _partsRepository.Create(part);
        await _partsRepository.SaveChangesAsync();
        return part;
    }

    public async Task<Part> UpdateAsync(int id, UpdateProductDto dto)
    {
        var part = await _partsRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Part not found");

        part.Name = dto.Name;
        part.Description = dto.Description;
        part.Price = dto.Price;
        part.StockQuantity = dto.StockQuantity;
        part.Category = dto.Category;
        part.PartNumber = dto.PartNumber;
        part.ImageUrl = dto.ImageUrl;
        part.UpdatedAt = DateTime.UtcNow;

        _partsRepository.Update(part);
        await _partsRepository.SaveChangesAsync();
        return part;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var part = await _partsRepository.GetByIdAsync(id);
        if (part == null) return false;

        _partsRepository.Delete(part);
        await _partsRepository.SaveChangesAsync();
        return true;
    }
}
