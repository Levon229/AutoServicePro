using System.ComponentModel.DataAnnotations;

namespace AutoServicePro.Application.DTOs;

public record CreateSparePartDto(
    [Required, StringLength(120)] string Name,
    [Required, StringLength(80)] string PartNumber,
    [Range(typeof(decimal), "0", "999999999")] decimal UnitPrice,
    [Range(0, int.MaxValue)] int StockQuantity);

public record SparePartResponseDto(
    int Id,
    string Name,
    string PartNumber,
    decimal UnitPrice,
    int StockQuantity);