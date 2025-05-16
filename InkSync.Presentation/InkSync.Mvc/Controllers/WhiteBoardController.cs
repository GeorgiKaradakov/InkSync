using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class WhiteBoardController : Controller
{
    private readonly IInviteService _inviteService;
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;

    public WhiteBoardController(
        IInviteService inviteService,
        ITokenService tokenService,
        IUserService userService
    )
    {
        this._inviteService = inviteService;
        this._tokenService = tokenService;
        this._userService = userService;
    }

    public IActionResult Index(Guid ID)
    {
        return View();
    }

    [HttpGet]
    public IActionResult GetInvitePopUp()
    {
        return PartialView("_InvitePopUp");
    }

    public IActionResult GetInvitationLink([FromBody] Dictionary<string, string> body)
    {
        var role = body["role"];
        var whiteboardID = Guid.Parse(body["whiteboardID"]);

        var claims = this._tokenService.GetUserInfoFromClaim(
            HttpContext.Session.GetString("access_token"),
            new[] { "id" }
        );

        var inviteLink = this._inviteService.CreateInvite(
            new InviteDTO
            {
                InviterID = Guid.Parse(claims["id"]),
                Role = role,
                WhiteboardID = whiteboardID,
            }
        );
        return Json(new { link = inviteLink });
    }

    [HttpPost]
    public async Task<IActionResult> GetUserEmails([FromBody] string query)
    {
        Console.WriteLine(query);
        return Json(await _userService.GetUserEmails(query));
    }
}
