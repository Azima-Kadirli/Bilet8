using Bilet8.Context;
using Bilet8.ViewModel.Course;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet8.Controllers;

public class CourseController : Controller
{
    private readonly AppDbContext _context;

    public CourseController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var course = await _context.Courses.Select(c => new CourseGetVM()
        {
            Id =  c.Id,
            Name =  c.Name,
            ReviewCount =  c.ReviewCount,
            TeacherName =  c.Teacher.Name,
            Image =  c.Image
        }).ToListAsync();
        return View(course);
    }
}