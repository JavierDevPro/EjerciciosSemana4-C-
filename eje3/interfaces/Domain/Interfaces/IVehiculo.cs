namespace interfaces.Domain.Interfaces;

public interface IVehiculo<T>
{
    void Manejar(int Id);
    bool Encender(int Id);
    IEnumerable<T> ListarPorOrigen(string origen);
}