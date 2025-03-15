using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class WhiteBoardController : Controller
{
    public WhiteBoardController() { }

    public IActionResult Index()
    {
        return View();
    }
}
