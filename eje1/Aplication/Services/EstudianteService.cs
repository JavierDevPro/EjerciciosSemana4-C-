using eje1.Domain.Interfaces;
using eje1.Domain.Models;
using eje1.Infraestructure;

namespace eje1.Aplication.Services;

public class EstudianteService : ICrud<Estudiante>
{
    private readonly AppDbContext _context;

    public EstudianteService(AppDbContext context)
    {
        _context = context;
    }
    
    public Task<Estudiante> Registrar(Estudiante entity)
    {
        _context.estudiantes.Add(entity);
        _context.SaveChanges();
        return Task.FromResult(entity); //asi devuelvo auto en async
    }

    public Task<Estudiante> Update(Estudiante entity)
    {
        _context.estudiantes.Update(entity);
        _context.SaveChanges();
        return Task.FromResult(entity);
    }

    public Task<IEnumerable<Estudiante>> Listar()
    {
        return Task.FromResult<IEnumerable<Estudiante>>(_context.estudiantes.ToList());
    }

    public Task<bool> Delete(int id)
    {
        var estudiante = _context.estudiantes.Find(id);
        if (estudiante == null) return Task.FromResult(false);
        else
        {
            return Task.FromResult(true);
        }
    }
}