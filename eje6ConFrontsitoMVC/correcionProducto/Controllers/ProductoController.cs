using correcionProducto.Models;
using Microsoft.AspNetCore.Mvc;

namespace correcionProducto.Controllers;

public class ProductoController : Controller
{
    private static List<Producto> _productos = new List<Producto>
    {
        new Producto { Id = 1, Nombre = "Cuchara", Descripcion = "Muy afilada", Precio = 200 },
        new Producto {Id = 2, Nombre = "Chocolate", Descripcion = "Rico", Precio = 1200}
    };

    public ProductoController()
    {
        if (_productos.Count == 0)
        {
            Store(new Producto{Id = 0, Nombre = "Basic Product", Descripcion = "No puden no haber productos", Precio = 1});
        }
    }

    public int lastProductId => (_productos.Count > 0) ? _productos.Max(p => p.Id) : 0;
    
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
        producto.Id = lastProductId + 1;
        _productos.Add(producto);
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int Id)
    {
        var producExistente = _productos.Find(p => p.Id == Id);
        if (producExistente == null) return NotFound();
        // if (DeleteAlert(producExistente))
        // {
            _productos.Remove(producExistente);
        // }
        return RedirectToAction("Index");
    }
    // public bool DeleteAlert(Producto producto)
    // {
    //     
    //     return View();
    // }

    public IActionResult Update(int Id)
    {
        var produc = _productos;
        var pro = produc.FirstOrDefault(prod => prod.Id== Id);
        if (pro == null) return NotFound();
        return View(pro);
    }

    public IActionResult Edit(Producto cambios)
    {
        var produc = _productos;
        var pro = produc.FirstOrDefault(prod => prod == cambios);

        pro.Nombre = cambios.Nombre;
        pro.Descripcion = cambios.Descripcion;
        pro.Precio = cambios.Precio;
        
        return RedirectToAction("Index");
    }
}