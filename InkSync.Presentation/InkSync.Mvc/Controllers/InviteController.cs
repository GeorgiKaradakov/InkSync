using InkSync.Application.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

[Authorize]
public class InviteController : Controller
{
    private readonly ITokenService _tokenService;
    private readonly IInviteService _inviteService;

    public InviteController(ITokenService tokenService, IInviteService inviteService)
    {
        this._tokenService = tokenService;
        this._inviteService = inviteService;
    }

    [HttpPost]
    public async Task<IActionResult> AcceptInvitation([FromBody] Guid inviteId)
    {
        var claims = _tokenService.GetUserInfoFromClaim(
            HttpContext.Session.GetString("access_token"),
            new[] { "id" }
        );

        var whiteboardId = await _inviteService.AcceptInvite(inviteId, Guid.Parse(claims["id"]));
        if (whiteboardId is null)
            return BadRequest(
                new { success = false, message = "Could not accept the invitation!" }
            );

        return Ok(new { success = true, whiteboardId = whiteboardId });
    }

    [HttpPost]
    public async Task<IActionResult> DeclineInvitation([FromBody] Guid inviteId)
    {
        if (await _inviteService.DeclineInvite(inviteId))
            return Ok(new { success = true });
        else
            return BadRequest(
                new { success = false, message = "Could not decline the invitation!" }
            );
    }
}
