using Bilet8.Context;
using Bilet8.Helper;
using Bilet8.Models;
using Bilet8.ViewModel.Course;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bilet8.Areas.Admin.Controllers;
[Area("Admin")]
public class CourseController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly string _folderPath;

    public CourseController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
        _folderPath = Path.Combine(_env.WebRootPath, "img");
    }

    public async Task<IActionResult> Index()
    {
        await _sendTeacherWithViewBag();
        var teachers = await _context.Courses.Select(t => new CourseGetVM()
        {
            Id =  t.Id,
            Name = t.Name,
            Image =  t.Image,
            ReviewCount =  t.ReviewCount,
            TeacherName = t.Teacher.Name
        }).ToListAsync();
        return View(teachers);
    }

    public async Task<IActionResult> Create()
    {
        await _sendTeacherWithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CourseCreateVM vm)
    {
        await _sendTeacherWithViewBag();
        
        if (!ModelState.IsValid)
            return View(vm);
        
        var existTeacher = await _context.Teachers.AnyAsync(a => a.Id == vm.TeacherId);
        if (!existTeacher)
        {
            ModelState.AddModelError("TeacherId", "This teacher is not found");
            return View(vm);
        }

        if (!vm.Image?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("Image", "Sekilin olcusu 2mb-dan cox ola bilmez");
            return View(vm);
        }

        if (!vm.Image?.CheckType("image")??false)
        {
            ModelState.AddModelError("Image", "Image tipli sekil yukleyin.");
            return View(vm);
        }

        string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);

        Course course = new()
        {
            Name =  vm.Name,
            Image = uniqueFileName,
            ReviewCount = vm.ReviewCount,
            TeacherId = vm.TeacherId,
        };

        await _context.Courses.AddAsync(course);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if(course == null)
            return NotFound();
        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        await _sendTeacherWithViewBag();
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
            return NotFound();
        CourseUpdateVM vm = new()
        {
            Name =  course.Name,
            ReviewCount =  course.ReviewCount,
            TeacherId = course.TeacherId,
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(CourseUpdateVM vm)
    {
        await _sendTeacherWithViewBag();
        if(!ModelState.IsValid)
            return View(vm);
        var existTeacher = await _context.Teachers.AnyAsync(a => a.Id == vm.TeacherId);
        if (!existTeacher)
        {
            ModelState.AddModelError("TeacherId", "This teacher is not found");
            return View(vm);
        }

        if (!vm.Image?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("Image", "Sekilin olcusu 2mb-dan cox ola bilmez");
            return View(vm);
        }

        if (!vm.Image?.CheckType("image")??false)
        {
            ModelState.AddModelError("Image", "Image tipli sekil yukleyin.");
            return View(vm);
        }

        var existCourse = await _context.Courses.FindAsync(vm.Id);
        if (existCourse is null)
            return NotFound();
        
        existCourse.Name = vm.Name;
        existCourse.ReviewCount = vm.ReviewCount;
        existCourse.TeacherId = vm.TeacherId;
        if (vm.Image is not null)
        {
            string newImagePath = await vm.Image.FileUploadAsync(_folderPath);
            string oldImage = Path.Combine(_folderPath, existCourse.Image);
            ExtensionMethod.DeleteFile(oldImage);
            existCourse.Image = newImagePath;
        }
        _context.Courses.Update(existCourse);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task _sendTeacherWithViewBag()
    {
        var teacher = await _context.Teachers.Select(t => new SelectListItem()
        {
            Text =  t.Name,
            Value = t.Id.ToString()
        }).ToListAsync();
        ViewBag.Teacher = teacher;
    }
}