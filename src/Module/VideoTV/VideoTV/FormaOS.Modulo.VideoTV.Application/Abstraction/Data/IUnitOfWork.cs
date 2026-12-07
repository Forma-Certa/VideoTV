namespace FormaOS.Modulo.VideoTV.Application.Abstraction.Data;
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
