using interfaces.Domain.Interfaces;
using interfaces.Domain.Models;

namespace interfaces.Application.Services;

public class UsuarioService : Irepositor<Usuario>
{
    private List<Usuario> usuarios = new List<Usuario>();
    
    public void agregar(Usuario entity)
    {
        usuarios.Add(entity);
        Console.WriteLine("Usuario Agregado!");
    }

    public IEnumerable<Usuario> listarTodo()
    {
        return usuarios;
    }
}