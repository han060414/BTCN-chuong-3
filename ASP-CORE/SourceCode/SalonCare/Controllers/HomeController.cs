using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonCare.Data;

namespace SalonCare.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = await db.Products.Include(x => x.Category)
            .Where(x => x.IsFeatured).OrderByDescending(x => x.CreatedAt).Take(6).ToListAsync();
        if (products.Count == 0)
            products = await db.Products.Include(x => x.Category).OrderByDescending(x => x.CreatedAt).Take(6).ToListAsync();
        ViewBag.Categories = await db.Categories.Include(x => x.Products).OrderBy(x => x.Name).ToListAsync();
        return View(products);
    }
    public IActionResult Privacy() => View();
    public IActionResult Error() => View();
}
