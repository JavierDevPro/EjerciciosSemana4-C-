using correcionProducto.Models;
using Microsoft.AspNetCore.Mvc;

namespace correcionProducto.Controllers;

public class ModalsController : Controller
{
    private static Modals _modal = new Modals { estado = true };
    
    public IActionResult Index()
    {
        return View(_modal);
    }
}