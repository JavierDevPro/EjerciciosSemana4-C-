using interfaces.Domain.Interfaces;

namespace interfaces.Domain.Models;

public class PagoEfectivo : IPago
{
    public void pagandoCantidad(int cantidad)
    {
        Console.WriteLine($"Recibiendo pago Efectivo de: {cantidad}");
    }
}