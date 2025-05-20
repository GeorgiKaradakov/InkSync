using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

[Authorize]
// [AllowAnonymous]
public class MyWhiteboardsController : Controller
{
    private readonly ITokenService _tokenService;
    private readonly IUserService _userService;
    private readonly IWhiteboardService _whiteboardService;
    private readonly INotificationService _notifService;

    public MyWhiteboardsController(
        ITokenService _tokenService,
        IUserService _userService,
        IWhiteboardService _whiteboardService,
        INotificationService notifService
    )
    {
        this._tokenService = _tokenService;
        this._userService = _userService;
        this._whiteboardService = _whiteboardService;
        this._notifService = notifService;
    }

    public async Task<IActionResult> Index()
    {
        return RedirectToAction("MyProjects", "MyWhiteboards", new { id = await GetUserID() });
    }

    public async Task<IActionResult> AllProjects(string userId)
    {
        if (string.IsNullOrEmpty(userId))
            userId = await GetUserID();

        return View(
            model: await _whiteboardService.GetWhiteboardsPerUser(Guid.Parse(userId), "all")
        );
    }

    public async Task<IActionResult> MyProjects(string userId)
    {
        if (string.IsNullOrEmpty(userId))
            userId = await GetUserID();

        return View(
            model: await _whiteboardService.GetWhiteboardsPerUser(Guid.Parse(userId), "My")
        );
        // return View(
        //     model: new List<WhiteboardDTO>()
        //     {
        //         new WhiteboardDTO
        //         {
        //             UserID = Guid.NewGuid(),
        //             WhiteboardID = Guid.NewGuid(),
        //             Name = "Georgi's Whiteboard",
        //             IsTrashed = false,
        //         },
        //     }
        // );
    }

    public async Task<IActionResult> SharedProjects(string userId)
    {
        if (string.IsNullOrEmpty(userId))
            userId = await GetUserID();

        return View(
            model: await _whiteboardService.GetWhiteboardsPerUser(Guid.Parse(userId), "shared")
        );
    }

    public async Task<IActionResult> DeletedProjects(string userId)
    {
        if (string.IsNullOrEmpty(userId))
            userId = await GetUserID();

        return View(
            model: await _whiteboardService.GetWhiteboardsPerUser(Guid.Parse(userId), "trashed")
        );
    }

    [HttpPost]
    public async Task<IActionResult> RestoreBoard([FromBody] string whiteboardID)
    {
        var userId = await GetUserID();
        var whiteboard = await _whiteboardService.GetWhiteboardByID(whiteboardID, userId);

        whiteboard.IsTrashed = false;
        await _whiteboardService.UpdateWhiteboard(whiteboard);

        return RedirectToAction("MyProjects", "MyWhiteboards", new { id = userId });
    }

    [HttpPost]
    public async Task<IActionResult> MoveToDeleted([FromBody] string whiteboardID)
    {
        var userId = await GetUserID();
        var whiteboard = await _whiteboardService.GetWhiteboardByID(whiteboardID, userId);

        whiteboard.IsTrashed = true;
        await _whiteboardService.UpdateWhiteboard(whiteboard);

        return RedirectToAction("MyProjects", "MyWhiteboards", new { id = userId });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteBoard([FromBody] string whiteboardId)
    {
        try
        {
            await _whiteboardService.DeleteWhiteboard(Guid.Parse(whiteboardId));
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        var userId = GetUserID()!;

        return RedirectToAction("MyProjects", "MyWhiteboards", new { id = userId });
    }

    [HttpPost]
    public async Task<IActionResult> CreateWhiteboard(string WhiteboardName)
    {
        var userId = await GetUserID();
        var whiteboard = await _whiteboardService.CreateWhiteboard(
            Guid.Parse(userId),
            WhiteboardName
        );
        return RedirectToAction("Index", "WhiteBoard", new { id = whiteboard });
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications()
    {
        var userId = await GetUserID();
        var notifs = await _notifService.GetNotificationsForUser(Guid.Parse(userId));

        return Json(notifs);
    }

    public IActionResult GetCreateWhiteboardForm()
    {
        return PartialView("_CreateWhiteboardForm");
    }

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
        ViewBag.UserId = claims["id"];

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
    //     ViewBag.UserId = "27D5A7F6-6ADD-48C1-AB43-2CFBCCCD76F9";
    //
    //     return ViewBag.UserId;
    // }
}
