using AutoServicePro.Application.Interfaces;
using AutoServicePro.Domain.Entities;
using AutoServicePro.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoServicePro.Infrastructure.Repositories;

public sealed class SparePartRepository(AppDbContext context)
    : Repository<SparePart>(context), ISparePartRepository
{
    // One UPDATE with a stock check, so two orders can't take the same last item.
    public async Task<bool> TryDecrementStockAsync(int id, int quantity)
    {
        var affectedRows = await Context.SpareParts
            .Where(part => part.Id == id && part.StockQuantity >= quantity)
            .ExecuteUpdateAsync(updates => updates.SetProperty(
                part => part.StockQuantity,
                part => part.StockQuantity - quantity));

        return affectedRows == 1;
    }
}
