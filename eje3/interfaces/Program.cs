using interfaces.Application.Services;
using interfaces.Domain.Interfaces;
using interfaces.Domain.Models;

namespace interfaces;

public class Program
{
    static void Main(string[] args)
    {
        var tes = new JugueteService();
        tes.CreateProduct(new Juguete(){Id=1,
            Nombre = "Tralalero",
            Franquicia = "Matel",
            Materiales = {"plastico",
                "acero", "Potaxio"},Precio = 3000, Publico = "todos"});
        tes.CreateProduct(new Juguete()
        {
            Id = 2,
            Nombre = "Bloques Mágicos",
            Franquicia = "MegaBrix",
            Materiales = { "plástico reforzado", "pigmentos no tóxicos" },
            Precio = 4500,
            Publico = "niños"
        });
        tes.CreateProduct(new Juguete()
        {
            Id = 3,
            Nombre = "SuperAventurera",
            Franquicia = "Wonder Dolls",
            Materiales = { "silicona", "tela", "plástico" },
            Precio = 5200,
            Publico = "niñas"
        });
        tes.CreateProduct(new Juguete()
        {
            Id = 4,
            Nombre = "RoboMate 3000",
            Franquicia = "EduTech",
            Materiales = { "aluminio", "circuitos", "pantalla LED" },
            Precio = 12500,
            Publico = "adolescentes"
        });
        
        foreach (var juguete in tes.ListAllProducts())
        {
            Console.WriteLine(juguete.Nombre);
        }

        tes.Delete(2);

        Console.WriteLine("Tes2 despus de eliminar!");
        foreach (var juguete in tes.ListAllProducts())
        {
            Console.WriteLine(juguete.Nombre);
        }
        
        var repo = new UsuarioService();
        repo.agregar(new Usuario{Nombre="Javier"});
        repo.agregar(new Usuario{Nombre="Edison"});
        
        foreach (var usu in repo.listarTodo())
        {
            Console.WriteLine($"- nombre Usu: {usu.Nombre}");
        }
        
        List<IPago> pagosRealizados = new List<IPago>()
        {
            new PagoEfectivo(),
            new PagoTarjeta()
        };
        
        foreach (var pagoFijo in pagosRealizados)
        {
            pagoFijo.pagandoCantidad(1500);
        }
    }
}