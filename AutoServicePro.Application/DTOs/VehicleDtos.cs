using System.ComponentModel.DataAnnotations;

namespace AutoServicePro.Application.DTOs;

public record CreateVehicleDto(
    [Required, StringLength(60)] string Make,
    [Required, StringLength(60)] string Model,
    [Range(1886, 2100)] int Year,
    [Required, StringLength(24)] string LicensePlate,
    [Required, StringLength(32)] string VIN,
    [Required, StringLength(120)] string OwnerName,
    [Required, StringLength(40)] string OwnerPhone);

public record VehicleResponseDto(
    int Id,
    string Make,
    string Model,
    int Year,
    string LicensePlate,
    string VIN,
    string OwnerName,
    string OwnerPhone);