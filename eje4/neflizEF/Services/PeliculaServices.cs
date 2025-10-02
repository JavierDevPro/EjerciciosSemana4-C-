using neflizEF.Data;
using neflizEF.Domain.Interfaces;
using neflizEF.Domain.Models;

namespace neflizEF.Services;

public class PeliculaServices : ICrud
{
    private readonly AppDbContext _context;

    public PeliculaServices()
    {
        
    }
    
    public void create(Pelicula pelicula)
    {
        _context.Peliculas.Add(pelicula);
        _context.SaveChanges();
    }
}