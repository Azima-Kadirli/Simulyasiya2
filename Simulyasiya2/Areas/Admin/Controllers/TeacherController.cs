using System.Threading.Tasks;
using Simulyasiya2.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulyasiya2.Context;
using Simulyasiya2.Models;
using Simulyasiya2.ViewModels.TeacherVM;


namespace Simulyasiya2.Areas.Admin.Controllers;
[Area("Admin")]

public class TeacherController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly string _folderPath;

    public TeacherController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
        _folderPath = Path.Combine(_env.WebRootPath,"img");
    }

    public async Task<IActionResult> Index()
    {
        var teachers = await _context.Teachers.Include(x=>x.Courses).Select(t=>new TeacherGetVM()
        {
            Id = t.Id,
            Name = t.Name,
            Surname = t.Surname,
            Rank = t.Rank,
            ImagePath = t.ImagePath,
            CourseName = string.Join(", ",t.Courses.Select(c=>c.Name))
        }).ToListAsync();
        return View(teachers);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(TeacherCreateVm vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        if (!vm.ImagePath.CheckSize(2))
        {
            ModelState.AddModelError("Image", "Seklin olcusu max 2mb ola biler");
            return View(vm);
        }

        if (!vm.ImagePath.CheckType("image"))
        {
            ModelState.AddModelError("Image", "yalniz image tipli yukleyin");
            return View(vm);
        }

        string uniqueFileName = await vm.ImagePath.SaveFileAsync(_folderPath);

        Teacher teacher = new()
        {
            Name = vm.Name,
            Surname= vm.Surname,
            Rank = vm.Rank,
            ImagePath = uniqueFileName 
        };

        await _context.AddAsync(teacher);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
        
    }

    public async Task<IActionResult> Delete(int id)
    {
        var teachers = await _context.Teachers.FindAsync(id);

        if (teachers == null)
            return NotFound();

        string deletedImagePath = Path.Combine(_folderPath,teachers.ImagePath);
        _context.Teachers.Remove(teachers);
        await _context.SaveChangesAsync();
        ExtensionMethods.DeleteFile(deletedImagePath);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var teacher = await _context.Teachers.Include(x=>x.Courses).FirstOrDefaultAsync(id);
        if(teacher == null)
            return NotFound();

        TeacherUpdateVM vm = new()
        {
            Name= teacher.Name,
            Surname = teacher.Surname,
            Rank = teacher.Rank,
            CourseName = string.Join(",", teacher.),
        };
    }


}
