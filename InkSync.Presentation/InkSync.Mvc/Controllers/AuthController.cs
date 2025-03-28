using InkSync.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class AuthController : Controller
{
    ILogger<AuthController> _logger;

    public AuthController(ILogger<AuthController> _logger)
    {
        this._logger = _logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Login(LoginUserDTO userDTO)
    {
        return RedirectToAction("Index", "MyWhiteboards");
    }

    public IActionResult Register(RegisterUserDTO userDTO)
    {
        return RedirectToAction("Index", "MyWhiteboards");
    }
}
