using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nazrinexam.Areas.Admin.ViewModels.EmployeeVM;
using Nazrinexam.DAL;
using Nazrinexam.Models;
using Nazrinexam.Utilities;

namespace Nazrinexam.Areas.Admin.Controllers
{
    [Area("Admin")]      
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public EmployeeController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Employee> employees = await _db.Employees.ToListAsync();
            return View(employees);
        }

        public async Task<IActionResult> Create()
        {   
           return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create (CreateEmployeeVM employeeVM)
        {
            if (employeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "add image");
            }

            if (employeeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "add only image");
            }

            if (employeeVM.ImageFile.Length > 2*1024*1024)
            {
                ModelState.AddModelError("ImageFile", "image length 2MB");
            }

            employeeVM.ImageUrl = employeeVM.ImageFile.SaveImage(_env, "images/employee");

            if(!ModelState.IsValid) {return View();}
            Employee employee = new Employee()
            {
                Name = employeeVM.Name,
                Surname = employeeVM.Surname,
                Description = employeeVM.Description,
            };
            await _db.Employees.AddAsync(employee);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]  
        public async Task<IActionResult> Delete(int? id)
        {
            Employee employee= await _db.Employees.FindAsync(id);
            employee.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            Employee employee = await _db.Employees.FindAsync(id);
            employee.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update (int? id)
        {
            Employee employee = await _db.Employees.FindAsync(id);
            UpdateEmployeeVM employeeVM = new UpdateEmployeeVM()
            {
                Name = employee.Name,
                Id = employee.Id,
                Surname = employee.Surname,
                Description = employee.Description,

            };
            return View(employeeVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateEmployeeVM employeeVM)
        {
            if (employeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "add image");
            }

            if (employeeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "add only image");
            }

            if (employeeVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "image length 2MB");
            }

            if(!ModelState.IsValid) {return View();}
            Employee oldEmployeeVM = await _db.Employees.FindAsync(employeeVM.Id);

            oldEmployeeVM.Name = employeeVM.Name;
            oldEmployeeVM.Id = employeeVM.Id;
            oldEmployeeVM.Surname = employeeVM.Surname;
            oldEmployeeVM.Description = employeeVM.Description;
            oldEmployeeVM.ImageUrl = employeeVM.ImageFile.SaveImage(_env, "images/employee");

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }

    }
}
