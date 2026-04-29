using Microsoft.AspNetCore.Mvc;

namespace MyCodexLms.Controllers;

public class CoursesController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Home");
}
