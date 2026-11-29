using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonCare.Data;
using SalonCare.Models;

namespace SalonCare.Controllers;

[Authorize]
public class CategoriesController(ApplicationDbContext db) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index() =>
        View(await db.Categories.Include(x => x.Products).OrderBy(x => x.Name).ToListAsync());

    public IActionResult Create() => View(new Category());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (await db.Categories.AnyAsync(x => x.Name == category.Name))
            ModelState.AddModelError(nameof(category.Name), "Tên thể loại đã tồn tại.");
        if (!ModelState.IsValid) return View(category);
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm thể loại.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Categories.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category input)
    {
        if (id != input.Id) return BadRequest();
        if (await db.Categories.AnyAsync(x => x.Id != id && x.Name == input.Name))
            ModelState.AddModelError(nameof(input.Name), "Tên thể loại đã tồn tại.");
        if (!ModelState.IsValid) return View(input);
        var item = await db.Categories.FindAsync(id);
        if (item is null) return NotFound();
        item.Name = input.Name;
        item.Description = input.Description;
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật thể loại.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Categories.Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Categories.Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return NotFound();
        if (item.Products.Count > 0)
        {
            TempData["Error"] = "Không thể xóa thể loại đang có sản phẩm.";
            return RedirectToAction(nameof(Index));
        }
        db.Categories.Remove(item);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa thể loại.";
        return RedirectToAction(nameof(Index));
    }
}
