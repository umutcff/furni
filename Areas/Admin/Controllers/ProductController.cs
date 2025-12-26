using System.Threading.Tasks;
using Furni_AppMPA101.Contexts;
using Furni_AppMPA101.Models;
using Furni_AppMPA101.ViewModels.ProductViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Furni_AppMPA101.Areas.Admin.Controllers;

[Area("Admin")]
[AutoValidateAntiforgeryToken]

public class ProductController(AppDbContext _context, IWebHostEnvironment _envoriment) : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.ToListAsync();
        List<ProductVM> productVMs = new List<ProductVM>();
        productVMs = products.Select(product => new ProductVM()
        {
            Id = product.Id,
            Name = product.Name,
            CreadetTime = product.CreadetTime,
            ImageUrl = product.ImageUrl,
            Price = product.Price,
            UpdatedDate = product.UpdatedDate,
        }).ToList();
        return View(productVMs);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateVM productVm)
    {
        if (!ModelState.IsValid)
        {
            return View(productVm);
        }

        string imagePath = Guid.NewGuid().ToString() + productVm.Image.FileName;
        string path = $@"{_envoriment.WebRootPath}/assets/images/{imagePath}";
        FileStream stream = new FileStream(path, FileMode.Create);
        await productVm.Image.CopyToAsync(stream);

        var product = new Product()
        {
            Name = productVm.Name,
            Price = productVm.Price,
            IsDeleted = false,
            CreadetTime = DateTime.UtcNow.AddHours(4),
         ImageName = imagePath,
         ImageUrl = $"https://localhost:7102/{path}"
        };
        await _context.AddAsync(product);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }


    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _context.Products.FindAsync(id);

        if (deleted == null)
        {
            return NotFound();
        }

        _context.Products.Remove(deleted);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var updated = await _context.Products.FindAsync(id);

        if (updated == null)
        {
            return NotFound();
        }
        return View(updated);
    }

    [HttpPost]
    public async Task<IActionResult> Update(Product product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        var existProduct = await _context.Products.FindAsync(product.Id);

        existProduct.Name = product.Name;
        existProduct.Price = product.Price;
        existProduct.ImageName = product.ImageName;
        existProduct.ImageUrl = product.ImageUrl;
        existProduct.CreadetTime = product.CreadetTime;
        existProduct.UpdatedDate = DateTime.UtcNow.AddHours(4);
        existProduct.IsDeleted = product.IsDeleted;

        _context.Products.Update(existProduct);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    [HttpGet]
    public async Task<IActionResult> Toggle(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        product.IsDeleted = !product.IsDeleted;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }


}


