
using FormaOs.Modulo.VideoTV.Domain.Base;

namespace FormaOS.Modulo.VideoTV.Infrastructure.Database;

public abstract class RepositorioBase<T> : IRepositorioBase<T> where T : class
{
    protected readonly VideoTVDbContext _context;
    protected readonly DbSet<T> _dbSet;

    protected RepositorioBase(VideoTVDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual void Adicionar(T entity)
    {
        _dbSet.Add(entity);

    }

    public virtual void Deletar(T entity)
    {
        _dbSet.Remove(entity);

    }

    public virtual async Task<T?> ObterPorIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> ObterTodosAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual void Atualizar(T entity)
    {
        _dbSet.Update(entity);

    }


}
