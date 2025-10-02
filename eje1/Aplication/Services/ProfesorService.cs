using eje1.Domain.Interfaces;
using eje1.Domain.Models;
using eje1.Infraestructure;

namespace eje1.Aplication.Services;

public class ProfesorService : ICrud<Profesor>
{
    private readonly AppDbContext _context;

    public ProfesorService(AppDbContext context)
    {
        _context = context;
    }
    
    public Task<Profesor> Registrar(Profesor entity)
    {
        _context.profesores.Add(entity);
        _context.SaveChanges();
        return Task.FromResult(entity); //asi devuelvo auto en async
    }

    public Task<Profesor> Update(Profesor entity)
    {
        _context.profesores.Update(entity);
        _context.SaveChanges();
        return Task.FromResult(entity);
    }

    public Task<IEnumerable<Profesor>> Listar()
    {
        return Task.FromResult<IEnumerable<Profesor>>(_context.profesores.ToList());
    }

    public Task<bool> Delete(int id)
    {
        var profesor = _context.profesores.Find(id);
        if (profesor == null) return Task.FromResult(false);
        else
        {
            return Task.FromResult(true);
        }
    }
}