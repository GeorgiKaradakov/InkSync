using InkSync.Application.DTOs;
using InkSync.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

[AllowAnonymous]
public class AuthController : Controller
{
    private readonly ILogger<AuthController> _logger;
    private readonly IAuthService _service;

    public AuthController(ILogger<AuthController> _logger, IAuthService _service)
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

        HttpContext.Session.SetString("access_token", authResult.AccessToken);

        Response.Cookies.Append(
            "refresh_token",
            authResult.RefreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = authResult.ExpiresAt,
            }
        );

        return RedirectToAction("Index", "MyWhiteboards");
    }

    public async Task<IActionResult> Register(RegisterUserDTO userDTO)
    {
        var authResult = await _service.RegisterUser(userDTO);

        HttpContext.Session.SetString("access_token", authResult.AccessToken);

        Response.Cookies.Append(
            "refresh_token",
            authResult.RefreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = authResult.ExpiresAt,
            }
        );

        return RedirectToAction("Index", "MyWhiteboards");
    }
}
