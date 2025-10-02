using Microsoft.AspNetCore.Mvc;
using mvcMaquinaCrud.Models;

namespace mvcMaquinaCrud.Controllers;

public class ProductoController : Controller
{
    private static List<Producto> _productos = new List<Producto>
    {
        new Producto { Id = 1, Nombre = "Cuchara", Descripcion = "Muy afilada", Precio = 200 },
        new Producto {Id = 2, Nombre = "Chocolate", Descripcion = "Rico", Precio = 1200}
    };
    public int lastProductId = _productos.Max(p => p.Id);
    
    public IActionResult Index()
    {
        return View(_productos);
    }

    public IActionResult Details(int Id)
    {
        var produc = _productos;
        var pro = produc.FirstOrDefault(prod => prod.Id== Id);
        if (pro == null) return NotFound();
        return View(pro);
    }

    public IActionResult Store(Producto producto)
    {
        producto.Id = ++lastProductId;
        _productos.Add(producto);
        return RedirectToAction("Index");
    }
}