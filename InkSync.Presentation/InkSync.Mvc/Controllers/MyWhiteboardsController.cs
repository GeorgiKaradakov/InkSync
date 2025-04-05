using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class MyWhiteboardsController : Controller
{
    // GET: Controllers
    [HttpGet]
    [Authorize]
    public ActionResult Index()
    {
        return View();
    }
}
