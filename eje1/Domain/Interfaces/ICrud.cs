using eje1.Domain.Models;

namespace eje1.Domain.Interfaces;

public interface ICrud<T> where T: Person
{
    // Las interfaces son contratos es decir que lo que se ingrese aqui si o si se tendra que implementar
    // tambien son un puente entre capas
    Task<T> Registrar(T entity);//una task es un objeto de tipo asincrono que hace lo que yo le especifique
    Task<T> Update(T entity);//La T es un objeto generico
    Task<IEnumerable<T>> Listar();
    Task<bool> Delete(int id);

}