namespace interfaces.Domain.Interfaces;

public interface Irepositor<T>
{
    void agregar(T entity);
    IEnumerable<T> listarTodo();
}