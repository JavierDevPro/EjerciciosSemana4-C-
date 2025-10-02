namespace interfaces.Domain.Models;

public class Juguete : Producto
{
    public string Franquicia { get; set; }
    public List<string> Materiales { get; set; } = new List<string>();
    public string Publico { get; set; }
}