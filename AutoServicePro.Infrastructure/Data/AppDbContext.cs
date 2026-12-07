using AutoServicePro.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoServicePro.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<SparePart> SpareParts => Set<SparePart>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<WorkOrderPart> WorkOrderParts => Set<WorkOrderPart>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>().HasIndex(vehicle => vehicle.LicensePlate).IsUnique();
        modelBuilder.Entity<Vehicle>().HasIndex(vehicle => vehicle.VIN).IsUnique();
        modelBuilder.Entity<SparePart>().HasIndex(part => part.PartNumber).IsUnique();
    }
}
