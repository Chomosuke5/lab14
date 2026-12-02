using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Lab11_Zarate_Frodo.Domain.Repositories;
using Lab11_Zarate_Frodo.Infrastructure.Context;

namespace Lab11_Zarate_Frodo.Infrastructure.Adapters;

public class GenericRepository<T> : IGenericRepository<T>
    where T : class
{
    private readonly TicketeraContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(TicketeraContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> FindAsync(
        Expression<Func<T, bool>> predicate)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }
}