using System.Diagnostics;
using InkSync.Application.Abstraction;
using InkSync.Mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly IWhiteBoardStateService _stateService;
    private static Guid FixedID = new Guid("b3f1a8c5-4d6e-41f7-9b8d-8c6f09e3a2b7");

    public HomeController(IWhiteBoardStateService stateService)
    {
        this._stateService = stateService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Whiteboard()
    {
        var state = _stateService.GetState(FixedID);
        return RedirectToAction("Index", "WhiteBoard", new { id = state.ID });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
