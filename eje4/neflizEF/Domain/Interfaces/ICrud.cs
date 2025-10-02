using neflizEF.Domain.Models;

namespace neflizEF.Domain.Interfaces;

public interface ICrud
{
    void create(Pelicula pelicula);
}