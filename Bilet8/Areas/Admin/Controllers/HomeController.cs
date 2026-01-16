using Microsoft.AspNetCore.Mvc;

namespace Bilet8.Areas.Admin.Controllers;
[Area("Admin")]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}