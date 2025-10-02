using Microsoft.AspNetCore.Mvc;

namespace firstMvc.Controllers;

public class HelloController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}