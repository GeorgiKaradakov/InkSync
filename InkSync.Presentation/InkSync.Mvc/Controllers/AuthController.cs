using InkSync.Application.DTOs;
using InkSync.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class AuthController : Controller
{
    private readonly ILogger<AuthController> _logger;
    private readonly IUserService _service;

    public AuthController(ILogger<AuthController> _logger, IUserService _service)
    {
        this._logger = _logger;
        this._service = _service;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Login(LoginUserDTO userDTO)
    {
        var authResult = await _service.LoginUser(userDTO);
        TempData["UserEmail"] = authResult.Email;
        return RedirectToAction("Index", "MyWhiteboards");
    }

    public async Task<IActionResult> Register(RegisterUserDTO userDTO)
    {
        var authResult = await _service.RegisterUser(userDTO);
        TempData["UserEmail"] = authResult.Email;
        return RedirectToAction("Index", "MyWhiteboards");
    }
}
