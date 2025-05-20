using System.Threading.Tasks;
using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

[Authorize]
public class InvitationPageController : Controller
{
    private readonly IInviteService _inviteService;
    private readonly IWhiteboardService _whiteboardService;
    private readonly ITokenService _tokenService;
    private readonly IUserService _userService;

    public InvitationPageController(
        IInviteService inviteService,
        IWhiteboardService whiteboardService,
        ITokenService tokenService,
        IUserService userService
    )
    {
        this._inviteService = inviteService;
        this._whiteboardService = whiteboardService;
        this._tokenService = tokenService;
        this._userService = userService;
    }

    [HttpGet]
    [Route("InvitationPage/Index/{id}")]
    public async Task<IActionResult> Index(Guid ID)
    {
        //everyone with the link has access
        InviteDTO invite = await _inviteService.GetInvite(ID);

        return View(model: invite);
    }

    public async Task<IActionResult> AcceptInvitation([FromBody] string InviteID)
    {
        var claims = _tokenService.GetUserInfoFromClaim(
            HttpContext.Session.GetString("access_token"),
            new[] { "id" }
        );

        var whiteboardID = await _inviteService.AcceptInvite(
            Guid.Parse(InviteID),
            Guid.Parse(claims["id"])
        );

        if (whiteboardID is not null)
            return RedirectToAction("Index", "WhiteBoard", new { id = whiteboardID });

        return RedirectToAction(
            "MyProjects",
            "MyWhiteboards",
            new { id = Guid.Parse(claims["id"]) }
        );
    }
}
