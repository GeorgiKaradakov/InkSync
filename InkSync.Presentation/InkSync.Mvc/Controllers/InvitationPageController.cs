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

    public async Task<IActionResult> AcceptInvitation([FromBody] string WhiteboardID)
    {
        var claims = _tokenService.GetUserInfoFromClaim(
            HttpContext.Session.GetString("access_token"),
            new[] { "id" }
        );

        if (
            await _whiteboardService.JoinWhiteboard(
                Guid.Parse(WhiteboardID),
                Guid.Parse(claims["id"])
            )
        )
        {
            return RedirectToAction("Index", "WhiteBoard", new { id = Guid.Parse(WhiteboardID) });
        }

        return RedirectToAction("MyProjects", "MyWhiteboards", Guid.Parse(claims["id"]));
    }
}
