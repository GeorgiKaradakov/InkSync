using System.Security.Claims;
using InkSync.Application.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

[Authorize]
public class MyWhiteboardsController : Controller
{
    private readonly ITokenService _tokenService;

    public MyWhiteboardsController(ITokenService _tokenService)
    {
        this._tokenService = _tokenService;
    }

    public IActionResult Index()
    {
        var token = HttpContext.Session.GetString("access_token");
        var claims = _tokenService.ValidateJwt(token!);
        var userName = claims!.Identity.Name;
        return View(model: userName);
    }

    public IActionResult Ping() => Ok();
}
