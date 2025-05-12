using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

[AllowAnonymous]
public class InvitationPage : Controller
{
    [HttpGet]
    [Route("InvitationPage/Index/{id}")]
    public IActionResult Index(Guid ID)
    {
        return View();
    }
}
