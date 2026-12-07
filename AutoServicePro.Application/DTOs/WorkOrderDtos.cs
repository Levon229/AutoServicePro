using System.ComponentModel.DataAnnotations;

namespace AutoServicePro.Application.DTOs;

public record WorkOrderPartRequestDto(
    [Range(1, int.MaxValue)] int SparePartId,
    [Range(1, int.MaxValue)] int Quantity);

public record CreateWorkOrderDto(
    [Range(1, int.MaxValue)] int VehicleId,
    [Required, StringLength(1000)] string IssueDescription,
    [Range(typeof(decimal), "0", "999999999")] decimal LaborCost,
    [Required] List<WorkOrderPartRequestDto> PartsToUse);

public record WorkOrderResponseDto(
    int Id,
    int VehicleId,
    string VehicleInfo,
    string IssueDescription,
    decimal LaborCost,
    decimal TotalCost,
    string Status,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    List<WorkOrderPartResponseDto> Parts);

public record WorkOrderPartResponseDto(int SparePartId, int Quantity, decimal UnitPrice);