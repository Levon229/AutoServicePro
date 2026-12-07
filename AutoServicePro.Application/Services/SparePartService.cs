using AutoServicePro.Application.DTOs;
using AutoServicePro.Application.Exceptions;
using AutoServicePro.Application.Interfaces;
using AutoServicePro.Domain.Entities;

namespace AutoServicePro.Application.Services;

public sealed class SparePartService(IRepository<SparePart> sparePartRepo) : ISparePartService
{
    public async Task<SparePartResponseDto> CreateSparePartAsync(CreateSparePartDto dto)
    {
        DtoValidator.Validate(dto);

        var partNumber = dto.PartNumber.Trim().ToUpperInvariant();
        if (await sparePartRepo.ExistsAsync(part => part.PartNumber == partNumber))
            throw new ConflictException("A spare part with this part number already exists.");

        var sparePart = new SparePart
        {
            Name = dto.Name.Trim(),
            PartNumber = partNumber,
            UnitPrice = dto.UnitPrice,
            StockQuantity = dto.StockQuantity
        };

        await sparePartRepo.AddAsync(sparePart);
        await sparePartRepo.SaveChangesAsync();

        return ToResponse(sparePart);
    }

    public async Task<SparePartResponseDto> GetSparePartByIdAsync(int id)
    {
        var part = await sparePartRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Spare part with ID {id} was not found.");

        return ToResponse(part);
    }

    public async Task<IEnumerable<SparePartResponseDto>> GetAllSparePartsAsync()
    {
        var parts = await sparePartRepo.GetAllAsync();
        return parts.Select(ToResponse);
    }

    private static SparePartResponseDto ToResponse(SparePart part) =>
        new(part.Id, part.Name, part.PartNumber, part.UnitPrice, part.StockQuantity);
}
