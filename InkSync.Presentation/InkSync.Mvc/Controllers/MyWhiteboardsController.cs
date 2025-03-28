using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    public class MyWhiteboardsController : Controller
    {
        // GET: Controllers
        public ActionResult Index()
        {
            return View(TempData["UserEmail"]);
        }
    }
}
