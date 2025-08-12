using Microsoft.EntityFrameworkCore;
using MyNote.Data;
using MyNote.Models.interfaces;

namespace MyNote.Models.Implementation;

public class Repository<T> : IGeneric<T> where T : class
{
    protected ApplicationDbContext _context { get; set; }
    private DbSet<T> _dbSet { get; set; }
    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }
    public async Task<int> DeleteAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity is null)
            return 0;
        _dbSet.Remove(entity);
        return await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {

        return await _dbSet.ToListAsync();
    }

    public async Task<T> GetByIdAsync(int id)
    {
        T entity = await _dbSet.FindAsync(id);
        if (entity == null) { throw new Exception($"Item with that id: {id} not found"); }
        return entity;
    }

    public async Task<int> UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        return await _context.SaveChangesAsync();
    }
}
