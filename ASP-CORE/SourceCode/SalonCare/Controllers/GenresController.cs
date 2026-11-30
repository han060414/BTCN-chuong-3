using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieStore.Data;
using MovieStore.Models;

namespace MovieStore.Controllers;

public class GenresController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await context.Genres.Include(x => x.Movies).OrderBy(x => x.Name).ToListAsync());

    [Authorize]
    public IActionResult Create() => View(new Genre());

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Genre genre)
    {
        if (await context.Genres.AnyAsync(x => x.Name == genre.Name))
            ModelState.AddModelError(nameof(genre.Name), "Tên thể loại đã tồn tại.");
        if (!ModelState.IsValid) return View(genre);
        context.Genres.Add(genre);
        await context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm thể loại.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var genre = await context.Genres.FindAsync(id);
        return genre == null ? NotFound() : View(genre);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Genre input)
    {
        if (id != input.ID) return NotFound();
        if (await context.Genres.AnyAsync(x => x.ID != id && x.Name == input.Name))
            ModelState.AddModelError(nameof(input.Name), "Tên thể loại đã tồn tại.");
        if (!ModelState.IsValid) return View(input);
        var genre = await context.Genres.FindAsync(id);
        if (genre == null) return NotFound();
        genre.Name = input.Name;
        await context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật thể loại.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var genre = await context.Genres.Include(x => x.Movies).FirstOrDefaultAsync(x => x.ID == id);
        return genre == null ? NotFound() : View(genre);
    }

    [HttpPost, ActionName("Delete"), Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var genre = await context.Genres.Include(x => x.Movies).FirstOrDefaultAsync(x => x.ID == id);
        if (genre == null) return NotFound();
        if (genre.Movies.Any())
        {
            TempData["Error"] = "Không thể xóa thể loại đang có phim.";
            return RedirectToAction(nameof(Index));
        }
        context.Genres.Remove(genre);
        await context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa thể loại.";
        return RedirectToAction(nameof(Index));
    }
}
