using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonCare.Data;
using SalonCare.Models;

namespace SalonCare.Controllers;

public class ProductsController(ApplicationDbContext db, IWebHostEnvironment env) : Controller
{
    private static readonly string[] Extensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = db.Products.Include(x => x.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.Description.Contains(search));
        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId);
        return View(new ProductListViewModel
        {
            Products = await query.OrderBy(x => x.Name).ToListAsync(),
            Categories = await db.Categories.OrderBy(x => x.Name).ToListAsync(),
            Search = search, CategoryId = categoryId
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await db.Products.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
        return product is null ? NotFound() : View(product);
    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View(new Product());
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (product.ImageUpload is not null && !ValidImage(product.ImageUpload))
            ModelState.AddModelError(nameof(product.ImageUpload), "Ảnh không hợp lệ hoặc vượt quá 5 MB.");
        if (!await db.Categories.AnyAsync(x => x.Id == product.CategoryId))
            ModelState.AddModelError(nameof(product.CategoryId), "Thể loại không tồn tại.");
        if (ModelState.IsValid)
        {
            product.ImageUrl = await SaveImage(product.ImageUpload) ?? "/images/no-image.svg";
            db.Products.Add(product);
            await db.SaveChangesAsync();
            TempData["Success"] = "Đã thêm sản phẩm.";
            return RedirectToAction(nameof(Index));
        }
        await LoadCategories(product.CategoryId);
        return View(product);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        await LoadCategories(product.CategoryId);
        return View(product);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product input)
    {
        if (id != input.Id) return BadRequest();
        if (input.ImageUpload is not null && !ValidImage(input.ImageUpload))
            ModelState.AddModelError(nameof(input.ImageUpload), "Ảnh không hợp lệ hoặc vượt quá 5 MB.");
        if (!await db.Categories.AnyAsync(x => x.Id == input.CategoryId))
            ModelState.AddModelError(nameof(input.CategoryId), "Thể loại không tồn tại.");
        if (!ModelState.IsValid)
        {
            await LoadCategories(input.CategoryId);
            return View(input);
        }

        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        product.Name = input.Name;
        product.Description = input.Description;
        product.Price = input.Price;
        product.Stock = input.Stock;
        product.CategoryId = input.CategoryId;
        product.IsFeatured = input.IsFeatured;
        var image = await SaveImage(input.ImageUpload);
        if (image is not null)
        {
            DeleteImage(product.ImageUrl);
            product.ImageUrl = image;
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete"), Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        if (await db.OrderItems.AnyAsync(x => x.ProductId == id))
        {
            TempData["Error"] = "Không thể xóa sản phẩm đã xuất hiện trong đơn hàng.";
            return RedirectToAction(nameof(Index));
        }
        DeleteImage(product.ImageUrl);
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategories(int? id = null) =>
        ViewBag.CategoryId = new SelectList(await db.Categories.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", id);

    private static bool ValidImage(IFormFile file) =>
        file.Length is > 0 and <= 5 * 1024 * 1024 && Extensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant());

    private async Task<string?> SaveImage(IFormFile? file)
    {
        if (file is null || file.Length == 0) return null;
        var folder = Path.Combine(env.WebRootPath, "images", "products");
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        await using var stream = new FileStream(Path.Combine(folder, name), FileMode.CreateNew);
        await file.CopyToAsync(stream);
        return $"/images/products/{name}";
    }

    private void DeleteImage(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !url.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase)) return;
        var path = Path.Combine(env.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
}
