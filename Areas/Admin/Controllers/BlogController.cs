using Furni_AppMPA101.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Furni_AppMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AutoValidateAntiforgeryToken]
    public class BlogController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var blogs = await _context.Blogs.Include(x => x.Employee).ToListAsync();
            return View(blogs);
        }


        
    }
}
