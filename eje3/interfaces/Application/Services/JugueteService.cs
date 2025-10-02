using interfaces.Domain.Interfaces;
using interfaces.Domain.Models;

namespace interfaces.Application.Services;

public class JugueteService : IProductCrud<Juguete>
{
    private List<Juguete> products = new List<Juguete>();
    
    public void CreateProduct(Juguete entity)
    {
        products.Add(entity);
        Console.WriteLine("Producto agregado con exito!");
    }

    public IEnumerable<Juguete> ListAllProducts()
    {
        return products;
    }

    public bool Delete(int Id)
    {
        try
        {
            var query = from p in products
                where Id == p.Id
                select p;

            if (query != null)
            {
                var producto = query.First();
                Console.WriteLine($"El producto se ha eliminado con exito");
                return products.Remove(producto);
            }
            Console.WriteLine($"El producto que esperas eliminar no esta en la DB {Id}.");
            return false;
        }
        catch
        {
            Console.WriteLine("Error al eliminar el producto");
            throw;
        }
    }
}