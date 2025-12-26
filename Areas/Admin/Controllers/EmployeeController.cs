using Furni_AppMPA101.Contexts;
using Furni_AppMPA101.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Furni_AppMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AutoValidateAntiforgeryToken]
    public class EmployeeController(AppDbContext _context) : Controller
    {

        public async Task<IActionResult> Index()
        {
            return View(await _context.Employees.ToListAsync());
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            await _context.AddAsync(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _context.Employees.FindAsync(id);

            if (deleted == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(deleted);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var updated = await _context.Employees.FindAsync(id);

            if (updated == null)
            {
                return NotFound();
            }
            return View(updated);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            var existProduct = await _context.Employees.FindAsync(employee.Id);

            existProduct.FirstName = employee.FirstName;
            existProduct.LastName = employee.LastName;
            existProduct.ImageName = employee.ImageName;
            existProduct.ImageUrl = employee.ImageUrl;
            existProduct.Position = employee.Position;
            existProduct.Description = employee.Description;


            _context.Employees.Update(existProduct);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
