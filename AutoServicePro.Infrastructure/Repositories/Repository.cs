using System.Linq.Expressions;
using AutoServicePro.Application.Interfaces;
using AutoServicePro.Domain.Entities;
using AutoServicePro.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoServicePro.Infrastructure.Repositories;

public class Repository<T>(AppDbContext context) : IRepository<T> where T : BaseEntity
{
    protected AppDbContext Context { get; } = context;

    public async Task<T?> GetByIdAsync(int id) => await Context.Set<T>().FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync() =>
        await Context.Set<T>().AsNoTracking().ToListAsync();

    public Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate) =>
        Context.Set<T>().AnyAsync(predicate);

    public async Task AddAsync(T entity) => await Context.Set<T>().AddAsync(entity);

    public Task SaveChangesAsync() => Context.SaveChangesAsync();
}
