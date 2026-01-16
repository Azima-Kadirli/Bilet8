using Bilet8.Context;
using Bilet8.Models;
using Bilet8.ViewModel.Teacher;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet8.Areas.Admin.Controllers;
[Area("Admin")]
public class TeacherController : Controller
{
    private readonly AppDbContext _context;

    public TeacherController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var teachers = await _context.Teachers.Select(t => new TeacherGetVM()
        {
            Id =  t.Id,
            Name = t.Name
        }).ToListAsync();
        return View(teachers);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(TeacherCreateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        Teacher teacher = new()
        {
            Name =  vm.Name
        };
        await _context.Teachers.AddAsync(teacher);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult> Delete(int id)
    {
        var teacher = await _context.Teachers.FindAsync(id);
        if (teacher is null)
            return NotFound();
        
        _context.Teachers.Remove(teacher);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var teacher = await _context.Teachers.FindAsync(id);
        if(teacher is null)
            return NotFound();

        TeacherUpdateVM vm = new()
        {
            Name =  teacher.Name    
        };
        return View(vm);
    }
    
    

    [HttpPost]
    public async Task<IActionResult> Update(TeacherUpdateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var teacher = await _context.Teachers.FindAsync(vm.Id);
        if (teacher is null)
            return NotFound();
        
        teacher.Name = vm.Name;
        _context.Teachers.Update(teacher);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}