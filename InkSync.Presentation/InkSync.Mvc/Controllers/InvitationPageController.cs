using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

[AllowAnonymous]
public class InvitationPage : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
