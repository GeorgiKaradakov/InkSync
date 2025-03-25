using InkSync.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class AuthController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Login(UserDTO userDTO)
    {
        return RedirectToAction("Index", "MyWhiteboards");
    }

    public IActionResult Register(UserDTO userDTO)
    {
        return RedirectToAction("Index", "MyWhiteboards");
    }
}
