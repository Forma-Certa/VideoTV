namespace FormaOs.Modulo.VideoTV.Domain.Base;

public interface IRepositorioBase<T> where T : class
{
    Task<IEnumerable<T>> ObterTodosAsync();
    Task<T?> ObterPorIdAsync(Guid id);
    void Adicionar(T entity);
    void Atualizar(T entity);
    void Deletar(T entity);
}
