namespace neflizEF.Domain.Models;

public abstract class Contenido
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public int Clasificacion { get; set; }
}