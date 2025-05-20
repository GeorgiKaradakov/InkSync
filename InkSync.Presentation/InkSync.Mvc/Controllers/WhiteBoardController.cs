using InkSync.Application.Abstraction;
using InkSync.Application.DTOs;
using InkSync.Infrastructure.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace InkSync.Mvc.Controllers;

public class WhiteBoardController : Controller
{
    private readonly IInviteService _inviteService;
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;
    private readonly INotificationService _notifService;
    private readonly IHubContext<NotificationHub> _hubContext;

    public WhiteBoardController(
        IInviteService inviteService,
        ITokenService tokenService,
        IUserService userService,
        INotificationService notifService,
        IHubContext<NotificationHub> hubContext
    )
    {
        this._inviteService = inviteService;
        this._tokenService = tokenService;
        this._userService = userService;
        this._notifService = notifService;
        this._hubContext = hubContext;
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

    [HttpPost]
    public async Task<IActionResult> SendInvitation(SendNotificationDTO dto)
    {
        var claims = this._tokenService.GetUserInfoFromClaim(
            HttpContext.Session.GetString("access_token"),
            new[] { "id", "email" }
        );

        var invite = new InviteDTO
        {
            ID = Guid.NewGuid(),
            InviterID = Guid.Parse(claims["id"]),
            WhiteboardID = Guid.Parse(dto.WhiteboardID),
            Role = dto.Role,
            InviteeID = Guid.Parse(claims["id"]),
        };

        await this._inviteService.CreateInvite(invite, dto.Email);

        var user = await this._userService.GetUserByEmailAsync(dto.Email);

        var notification = await this._notifService.CreateNotification(
            new NotificationDTO
            {
                ID = Guid.NewGuid(),
                ReceiverID = user.ID,
                Message = $"{user.FirstName} {user.LastName} invited you to their whiteboard!",
                SendAt = DateTime.UtcNow,
                IsRead = false,
                IsInvite = true,
                InviteID = invite.ID,
            }
        );

        await _hubContext.Clients.User(user.ID.ToString()).SendAsync("ReceiveInvite", notification);
        return RedirectToAction("Index", "WhiteBoard", new { id = dto.WhiteboardID });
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
