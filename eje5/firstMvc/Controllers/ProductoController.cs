using firstMvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace firstMvc.Controllers;

public class ProductoController: Controller
{
    public IActionResult Index()
    {
        var prod = new List<Producto>
        {
            new Producto { ID = 1, Nombre = "Cuchara", Descripcion = "Muy afilada", Precio = 200 },
            new Producto{ID = 2, Nombre = "Chocolate", Descripcion = "Rico", Precio = 1200}
        };
        return View(prod);
    }
}