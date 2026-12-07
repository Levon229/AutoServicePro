using AutoServicePro.Application.Interfaces;
using AutoServicePro.Domain.Entities;
using AutoServicePro.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoServicePro.Infrastructure.Repositories;

public sealed class WorkOrderRepository(AppDbContext context)
    : Repository<WorkOrder>(context), IWorkOrderRepository
{
    public Task<WorkOrder?> GetByIdWithVehicleAsync(int id) =>
        Context.WorkOrders
            .Include(order => order.Vehicle)
            .Include(order => order.UsedParts)
            .SingleOrDefaultAsync(order => order.Id == id);

    public async Task<IReadOnlyList<WorkOrder>> GetAllWithVehicleAsync() =>
        await Context.WorkOrders
            .AsNoTracking()
            .Include(order => order.Vehicle)
            .Include(order => order.UsedParts)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();
}
