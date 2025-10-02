using Microsoft.AspNetCore.Mvc;

namespace secondMvc.Controllers;

public class UserController : Controller
{
    public IActionResult Index()
    {
        
        return View();
    }
}