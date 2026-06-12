using Microsoft.EntityFrameworkCore;
using RentalPricing.IRepository;

namespace RentalPricing.Repositories;

public class BaseRepository<T>(ApplicationDbContext context) : IBaseRepository<T>
    where T : class
{

    public virtual async Task<List<T>> GetAll(object? id = null)
    {
        var query = context.Set<T>().AsNoTracking();
        
        return await query.ToListAsync(); 
    }

    public virtual async Task<T> Create(T entity)
    {
        await context.Set<T>().AddAsync(entity);
        return entity;
    }

    public virtual async Task<T?> Update(T entity, object id)
    {
        var existing = await context.Set<T>().FindAsync(id);
        if (existing == null) return null;
        
        context.Entry(existing).CurrentValues.SetValues(entity);
        
        return entity;
    }

    public virtual async Task<T?> Delete(object id)
    {
        var  existing = await context.Set<T>().FindAsync(id);
        if (existing == null) return null;
        
        context.Set<T>().Remove(existing);
        return existing;
    }
}