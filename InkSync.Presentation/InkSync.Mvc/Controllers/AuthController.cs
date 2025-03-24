using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class AuthController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
