using Microsoft.AspNetCore.Mvc;

namespace InkSync.Mvc.Controllers;

public class UtilsController : Controller
{
    [HttpPost]
    public IActionResult GetConfirmPopUp([FromBody] Dictionary<string, string> data)
    {
        return PartialView(
            "_DeleteConfirm",
            new List<string> { data["header"], data["message"], data["action"] }
        );
    }
}
