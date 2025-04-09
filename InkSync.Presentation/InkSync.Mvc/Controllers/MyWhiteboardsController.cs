using System.Security.Claims;
using InkSync.Application.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

[Authorize]
// [AllowAnonymous]
[Route("MyWhiteboards")]
public class MyWhiteboardsController : Controller
{
    private readonly ITokenService _tokenService;

    public MyWhiteboardsController(ITokenService _tokenService)
    {
        this._tokenService = _tokenService;
    }

    [HttpGet("Index")]
    public IActionResult Index()
    {
        return RedirectToAction("MyProjects", "MyWhiteboards", new { id = GetUserID() });
    }

    [HttpGet("AllProjects/{userId}")]
    public IActionResult AllProjects(string userId)
    {
        return View(model: GetUserID());
    }

    [HttpGet("MyProjects/{userId}")]
    public IActionResult MyProjects(string userId)
    {
        return View(model: GetUserID());
    }

    [HttpGet("SharedProjects/{userId}")]
    public IActionResult SharedProjects(string userId)
    {
        return View(model: GetUserID());
    }

    [HttpGet("TrashedProjects/{userId}")]
    public IActionResult TrashedProjects(string userId)
    {
        return View(model: GetUserID());
    }

    [HttpGet("Ping")]
    public IActionResult Ping() => Ok();

    private string GetUserID()
    {
        var claims = this._tokenService.GetUserInfoFromClaim(
            HttpContext.Session.GetString("access_token"),
            new[] { "id" }
        );

        return claims["id"];
    }
}
