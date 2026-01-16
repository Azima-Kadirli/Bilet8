using Bilet8.Context;
using Bilet8.ViewModel.Course;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet8.Controllers;

public class HomeController : Controller
{

    public  IActionResult Index()
    {
        return View();
    }
}