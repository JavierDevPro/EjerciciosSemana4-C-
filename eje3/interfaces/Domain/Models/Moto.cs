namespace interfaces.Domain.Models;

public class Moto : Vehiculo
{
    public string marca { get; set; }
    public string serie { get; set; }
    public string modelo { get; set; }
    
    public int cantidadRuedas { get; set; }
}