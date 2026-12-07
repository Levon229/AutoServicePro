using System.ComponentModel.DataAnnotations;
using AutoServicePro.Application.DTOs;
using AutoServicePro.Application.Exceptions;
using AutoServicePro.Application.Interfaces;
using AutoServicePro.Domain.Entities;

namespace AutoServicePro.Application.Services;

public sealed class VehicleService(IRepository<Vehicle> vehicleRepo) : IVehicleService
{
    public async Task<VehicleResponseDto> CreateVehicleAsync(CreateVehicleDto dto)
    {
        DtoValidator.Validate(dto);

        if (dto.Year > DateTime.UtcNow.Year + 1)
            throw new ValidationException("Vehicle year cannot be in the future.");

        var plate = Normalize(dto.LicensePlate);
        var vin = Normalize(dto.VIN);

        if (await vehicleRepo.ExistsAsync(vehicle => vehicle.LicensePlate == plate || vehicle.VIN == vin))
            throw new ConflictException("A vehicle with this license plate or VIN already exists.");

        var vehicle = new Vehicle
        {
            Make = dto.Make.Trim(),
            Model = dto.Model.Trim(),
            Year = dto.Year,
            LicensePlate = plate,
            VIN = vin,
            OwnerName = dto.OwnerName.Trim(),
            OwnerPhone = dto.OwnerPhone.Trim()
        };

        await vehicleRepo.AddAsync(vehicle);
        await vehicleRepo.SaveChangesAsync();

        return ToResponse(vehicle);
    }

    public async Task<VehicleResponseDto> GetVehicleByIdAsync(int id)
    {
        var vehicle = await vehicleRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Vehicle with ID {id} was not found.");

        return ToResponse(vehicle);
    }

    public async Task<IEnumerable<VehicleResponseDto>> GetAllVehiclesAsync()
    {
        var vehicles = await vehicleRepo.GetAllAsync();
        return vehicles.Select(ToResponse);
    }

    private static string Normalize(string value) => value.Trim().ToUpperInvariant();

    private static VehicleResponseDto ToResponse(Vehicle vehicle) => new(
        vehicle.Id,
        vehicle.Make,
        vehicle.Model,
        vehicle.Year,
        vehicle.LicensePlate,
        vehicle.VIN,
        vehicle.OwnerName,
        vehicle.OwnerPhone);
}
