using interfaces.Domain.Interfaces;

namespace interfaces.Domain.Models;

public class PagoTarjeta : IPago
{
    public void pagandoCantidad(int cantidad)
    {
        Console.WriteLine($"Recibiendo pago por Tarjeta de: {cantidad}");
    }
}