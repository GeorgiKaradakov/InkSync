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

    public IActionResult Index(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl ?? "/";
        Tuple<RegisterUserDTO, LoginUserDTO> model = new(new RegisterUserDTO(), new LoginUserDTO());
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Login(
        [Bind(Prefix = "Item2")] LoginUserDTO userDTO,
        [FromForm(Name = "Item2.returnUrl")] string? returnUrl
    )
    {
        if (!ModelState.IsValid)
        {
            userDTO.Password = "";
            return View(
                "Index",
                model: new Tuple<RegisterUserDTO, LoginUserDTO>(new RegisterUserDTO(), userDTO)
            );
        }

        try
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

            return Redirect(returnUrl ?? "/");
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("Item2", ex.Message);
            return View(
                "Index",
                model: new Tuple<RegisterUserDTO, LoginUserDTO>(new RegisterUserDTO(), userDTO)
            );
        }
    }

    [HttpPost]
    public async Task<IActionResult> Register(
        [Bind(Prefix = "Item1")] RegisterUserDTO userDTO,
        [FromForm(Name = "Item2.returnUrl")] string? returnUrl
    )
    {
        if (!ModelState.IsValid)
        {
            userDTO.Password = "";
            userDTO.RepeatPassword = "";
            return View(
                "Index",
                model: new Tuple<RegisterUserDTO, LoginUserDTO>(userDTO, new LoginUserDTO())
            );
        }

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

        return Redirect(returnUrl ?? "/");
    }
}
