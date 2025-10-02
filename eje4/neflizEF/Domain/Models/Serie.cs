namespace neflizEF.Domain.Models;

public class Serie : Contenido
{
    public int Id { get; set; }
    public int Temporadas { get; set; }
    public int NumCapitulos { get; set; }
    public List<Episodio> Episodios { get; set; }
}