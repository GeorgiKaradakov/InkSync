using System.Security.Claims;
using InkSync.Application.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

[Authorize]
// [AllowAnonymous]
public class MyWhiteboardsController : Controller
{
    private readonly ITokenService _tokenService;
    private readonly IUserService _userService;

    public MyWhiteboardsController(ITokenService _tokenService, IUserService _userService)
    {
        this._tokenService = _tokenService;
        this._userService = _userService;
    }

    public async Task<IActionResult> Index()
    {
        return RedirectToAction("MyProjects", "MyWhiteboards", new { id = await GetUserID() });
    }

    public async Task<IActionResult> AllProjects(string userId)
    {
        return View(model: await GetUserID());
    }

    public async Task<IActionResult> MyProjects(string userId)
    {
        return View(model: await GetUserID());
    }

    public async Task<IActionResult> SharedProjects(string userId)
    {
        return View(model: await GetUserID());
    }

    public async Task<IActionResult> TrashedProjects(string userId)
    {
        return View(model: await GetUserID());
    }

    public IActionResult Ping() => Ok();

    private async Task<string> GetUserID()
    {
        var claims = this._tokenService.GetUserInfoFromClaim(
            HttpContext.Session.GetString("access_token"),
            new[] { "id" }
        );

        var user = await _userService.GetUserByIdAsync(Guid.Parse(claims["id"]));
        if (user is null)
            throw new ArgumentException("Invalid ID");

        ViewBag.Username = user.UserName;
        ViewBag.Name = $"{user.FirstName} {user.LastName[0]}.";

        return claims["id"];
    }

    // private async Task<string> GetUserID()
    // {
    //     // var claims = this._tokenService.GetUserInfoFromClaim(
    //     //     HttpContext.Session.GetString("access_token"),
    //     //     new[] { "id", "username", "email" }
    //     // );
    //
    //     ViewBag.Username = "gkaradakovg12345";
    //     ViewBag.Name = "Georgi K.";
    //
    //     return "12345";
    // }
}
