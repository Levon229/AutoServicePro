using System.ComponentModel.DataAnnotations;
using AutoServicePro.Application.DTOs;
using AutoServicePro.Application.Exceptions;
using AutoServicePro.Application.Interfaces;
using AutoServicePro.Domain.Entities;
using AutoServicePro.Domain.Enums;

namespace AutoServicePro.Application.Services;

public sealed class WorkOrderService(
    IWorkOrderRepository workOrderRepo,
    IRepository<Vehicle> vehicleRepo,
    ISparePartRepository sparePartRepo,
    ITransactionManager transactionManager) : IWorkOrderService
{
    public async Task<WorkOrderResponseDto> CreateWorkOrderAsync(CreateWorkOrderDto dto)
    {
        DtoValidator.Validate(dto);
        foreach (var part in dto.PartsToUse)
            DtoValidator.Validate(part);

        return await transactionManager.ExecuteInTransactionAsync(async () =>
        {
            var vehicle = await vehicleRepo.GetByIdAsync(dto.VehicleId)
                ?? throw new KeyNotFoundException($"Vehicle with ID {dto.VehicleId} was not found.");

            var workOrder = new WorkOrder
            {
                VehicleId = vehicle.Id,
                Vehicle = vehicle,
                IssueDescription = dto.IssueDescription.Trim(),
                LaborCost = dto.LaborCost,
                TotalCost = dto.LaborCost
            };

            // Same part can be sent twice, take it from stock once.
            var requested = dto.PartsToUse
                .GroupBy(part => part.SparePartId)
                .Select(group => (Id: group.Key, Quantity: group.Sum(part => (long)part.Quantity)));

            foreach (var (partId, total) in requested)
            {
                if (total > int.MaxValue)
                    throw new ValidationException($"Requested quantity for spare part {partId} is too large.");

                var quantity = (int)total;
                var part = await sparePartRepo.GetByIdAsync(partId)
                    ?? throw new KeyNotFoundException($"Spare part with ID {partId} was not found.");

                if (!await sparePartRepo.TryDecrementStockAsync(part.Id, quantity))
                    throw new ConflictException(
                        $"Not enough stock for '{part.Name}'. Available: {part.StockQuantity}, requested: {quantity}.");

                workOrder.UsedParts.Add(new WorkOrderPart
                {
                    SparePartId = part.Id,
                    Quantity = quantity,
                    UnitPriceAtTime = part.UnitPrice
                });
                workOrder.TotalCost += part.UnitPrice * quantity;
            }

            await workOrderRepo.AddAsync(workOrder);
            await workOrderRepo.SaveChangesAsync();

            return ToResponse(workOrder);
        });
    }

    public async Task<WorkOrderResponseDto> GetWorkOrderByIdAsync(int workOrderId) =>
        ToResponse(await GetOrderAsync(workOrderId));

    public async Task<IEnumerable<WorkOrderResponseDto>> GetAllWorkOrdersAsync()
    {
        var orders = await workOrderRepo.GetAllWithVehicleAsync();
        return orders.Select(ToResponse);
    }

    public async Task<WorkOrderResponseDto> CompleteWorkOrderAsync(int workOrderId)
    {
        var order = await GetOrderAsync(workOrderId);

        if (order.Status == WorkOrderStatus.Completed)
            return ToResponse(order);

        if (order.Status != WorkOrderStatus.InProgress)
            throw new ConflictException($"A work order with status '{order.Status}' cannot be completed.");

        order.Status = WorkOrderStatus.Completed;
        order.CompletedAt = DateTime.UtcNow;
        await workOrderRepo.SaveChangesAsync();

        return ToResponse(order);
    }

    private async Task<WorkOrder> GetOrderAsync(int id) =>
        await workOrderRepo.GetByIdWithVehicleAsync(id)
        ?? throw new KeyNotFoundException($"Work order with ID {id} was not found.");

    private static WorkOrderResponseDto ToResponse(WorkOrder order)
    {
        var vehicleInfo = order.Vehicle is null
            ? $"Vehicle #{order.VehicleId}"
            : $"{order.Vehicle.Year} {order.Vehicle.Make} {order.Vehicle.Model} ({order.Vehicle.LicensePlate})";

        return new WorkOrderResponseDto(
            order.Id,
            order.VehicleId,
            vehicleInfo,
            order.IssueDescription,
            order.LaborCost,
            order.TotalCost,
            order.Status.ToString(),
            order.CreatedAt,
            order.CompletedAt,
            order.UsedParts
                .Select(part => new WorkOrderPartResponseDto(part.SparePartId, part.Quantity, part.UnitPriceAtTime))
                .ToList());
    }
}
