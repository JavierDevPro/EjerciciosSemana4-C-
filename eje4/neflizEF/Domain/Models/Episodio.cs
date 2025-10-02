namespace neflizEF.Domain.Models;

public class Episodio : Serie
{

    public int Id { get; set; }
    public string TituloE { get; set; }
    public int TemporadaE { get; set; }
}