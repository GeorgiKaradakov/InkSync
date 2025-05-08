using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class WhiteBoardController : Controller
{
    public WhiteBoardController() { }

    public IActionResult Index(Guid ID)
    {
        return View();
    }

    [HttpGet]
    public IActionResult GetInvitePopUp()
    {
        return PartialView("_InvitePopUp");
    }
}
