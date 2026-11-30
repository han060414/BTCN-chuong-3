using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieStore.Data;
using MovieStore.Extension;
using MovieStore.Models;

namespace MovieStore.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;

    public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
    {
        _context = context; _env = env; _config = config;
    }

    public async Task<IActionResult> Index(string searchString, int? genreID)
    {
        var movies = _context.Movies.Include(x => x.GenreObj).AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchString))
            movies = movies.Where(x => x.Title.Contains(searchString) || x.Summary.Contains(searchString));
        if (genreID.HasValue) movies = movies.Where(x => x.GenreID == genreID.Value);
        ViewData["CurrentFilter"] = searchString;
        ViewData["GenreID"] = new SelectList(await _context.Genres.OrderBy(x => x.Name).ToListAsync(), "ID", "Name", genreID);
        return View(await movies.OrderBy(x => x.Title).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.Include(x => x.GenreObj).FirstOrDefaultAsync(x => x.ID == id);
        return movie == null ? NotFound() : View(movie);
    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        await LoadGenres();
        return View(new Movie { ReleaseDate = DateTime.Today.AddDays(1) });
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (movie.PictureUpload != null && !IsValidImage(movie.PictureUpload))
            ModelState.AddModelError(nameof(movie.PictureUpload), "Chỉ nhận JPG, JPEG, PNG, GIF hoặc WEBP, tối đa 5 MB.");
        if (ModelState.IsValid)
        {
            movie.GenreID = int.Parse(movie.Genre);
            movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.svg";
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã thêm phim mới.";
            return RedirectToAction(nameof(Index));
        }
        await LoadGenres(movie.Genre);
        return View(movie);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        movie.Genre = movie.GenreID?.ToString();
        await LoadGenres(movie.Genre);
        return View(movie);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie input)
    {
        if (id != input.ID) return NotFound();
        if (input.PictureUpload != null && !IsValidImage(input.PictureUpload))
            ModelState.AddModelError(nameof(input.PictureUpload), "Chỉ nhận JPG, JPEG, PNG, GIF hoặc WEBP, tối đa 5 MB.");
        if (!ModelState.IsValid)
        {
            await LoadGenres(input.Genre);
            return View(input);
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        movie.Title = input.Title;
        movie.Summary = input.Summary;
        movie.ReleaseDate = input.ReleaseDate;
        movie.Genre = input.Genre;
        movie.GenreID = int.Parse(input.Genre);
        movie.Price = input.Price;
        movie.Rated = input.Rated;

        var newPath = await SaveImageAsync(input.PictureUpload);
        if (newPath != null) { DeleteImage(movie.PicturePath); movie.PicturePath = newPath; }
        else if (string.IsNullOrEmpty(movie.PicturePath)) movie.PicturePath = "/images/no-image.svg";

        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật thông tin phim.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.Include(x => x.GenreObj).FirstOrDefaultAsync(x => x.ID == id);
        return movie == null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete"), Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        if (await _context.ChiTietHoaDons.AnyAsync(x => x.MaMovie == id))
        {
            TempData["Error"] = "Không thể xóa phim đã xuất hiện trong hóa đơn.";
            return RedirectToAction(nameof(Index));
        }
        DeleteImage(movie.PicturePath);
        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa phim.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Cart() => View("AddToCart", HttpContext.Session.Get<HoaDon>("HoaDon"));

    public async Task<IActionResult> AddToCart(int id)
    {
        var movie = await _context.Movies.FirstOrDefaultAsync(x => x.ID == id);
        if (movie == null) return RedirectToAction(nameof(Index));
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        var chiTiet = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == id);
        if (chiTiet == null)
            hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon { MaMovie = id, MovieObj = movie, SoLuong = 1 });
        else { chiTiet.SoLuong++; chiTiet.MovieObj = movie; }
        hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
        HttpContext.Session.Set("HoaDon", hoaDon);
        TempData["Success"] = "Đã thêm phim vào giỏ hàng.";
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCart(int maMovie, int soLuong)
    {
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        var chiTiet = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovie);
        if (chiTiet != null)
        {
            if (soLuong <= 0) hoaDon.ChiTietHoaDons.Remove(chiTiet);
            else
            {
                var movie = await _context.Movies.FindAsync(maMovie);
                if (movie == null) hoaDon.ChiTietHoaDons.Remove(chiTiet);
                else { chiTiet.MovieObj = movie; chiTiet.SoLuong = Math.Clamp(soLuong, 1, 99); }
            }
        }
        hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
        HttpContext.Session.Set("HoaDon", hoaDon);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int maMovies)
    {
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        var chiTiet = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovies);
        if (chiTiet != null) hoaDon.ChiTietHoaDons.Remove(chiTiet);
        hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
        HttpContext.Session.Set("HoaDon", hoaDon);
        return RedirectToAction(nameof(Cart));
    }

    [HttpGet]
    public IActionResult Checkout()
    {
        var cart = HttpContext.Session.Get<HoaDon>("HoaDon");
        if (cart.ChiTietHoaDons.Count == 0)
        {
            TempData["Error"] = "Giỏ hàng đang trống.";
            return RedirectToAction(nameof(Cart));
        }
        return View(new ShippingDetail { ReleaseDate = DateTime.Today.AddDays(1) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(ShippingDetail detail)
    {
        var cart = HttpContext.Session.Get<HoaDon>("HoaDon");
        if (cart.ChiTietHoaDons.Count == 0) ModelState.AddModelError("", "Giỏ hàng đang trống.");

        var ids = cart.ChiTietHoaDons.Select(x => x.MaMovie).ToList();
        var currentMovies = await _context.Movies.Where(x => ids.Contains(x.ID)).ToDictionaryAsync(x => x.ID);
        foreach (var item in cart.ChiTietHoaDons)
            if (!currentMovies.ContainsKey(item.MaMovie)) ModelState.AddModelError("", "Một phim trong giỏ không còn tồn tại.");

        if (!ModelState.IsValid) return View(detail);

        var order = new HoaDon
        {
            NgayLap = DateTime.Now,
            TongTien = cart.ChiTietHoaDons.Sum(x => x.SoLuong * currentMovies[x.MaMovie].Price)
        };
        foreach (var item in cart.ChiTietHoaDons)
            order.ChiTietHoaDons.Add(new ChiTietHoaDon { MaMovie = item.MaMovie, SoLuong = item.SoLuong });

        _context.HoaDons.Add(order);
        await _context.SaveChangesAsync();
        detail.MaHoaDon = order.MaHoaDon;
        _context.ShippingDetails.Add(detail);
        await _context.SaveChangesAsync();

        var from = _config["Email:Address"];
        var appPassword = _config["Email:AppPassword"];
        if (!string.IsNullOrWhiteSpace(from) && !string.IsNullOrWhiteSpace(appPassword))
        {
            var body = new StringBuilder()
                .AppendLine("<h2>Cảm ơn bạn đã đặt phim tại MovieStore</h2>")
                .AppendLine($"<p>Mã hóa đơn: <b>{order.MaHoaDon}</b></p>")
                .AppendLine($"<p>Tổng tiền: <b>{order.TongTien:N0} VNĐ</b></p>")
                .AppendLine($"<p>Địa chỉ nhận: {System.Net.WebUtility.HtmlEncode(detail.Address)}</p>")
                .ToString();
            await EmailServiceNew.SendMailGoogleSmtp(from, detail.Email, "Xác nhận đơn hàng MovieStore", body, from, appPassword);
        }
        HttpContext.Session.Remove("HoaDon");
        return View("CheckoutCompleted", order);
    }

    private async Task LoadGenres(string selected = null) =>
        ViewData["Genre"] = new SelectList(await _context.Genres.OrderBy(x => x.Name).ToListAsync(), "ID", "Name", selected);

    private static bool IsValidImage(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return file.Length > 0 && file.Length <= 5 * 1024 * 1024 &&
            new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext);
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0) return null;
        var folder = Path.Combine(_env.WebRootPath, "images", "movies");
        Directory.CreateDirectory(folder);
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = Guid.NewGuid().ToString("N") + ext;
        await using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
        await file.CopyToAsync(stream);
        return "/images/movies/" + fileName;
    }

    private void DeleteImage(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !path.StartsWith("/images/movies/", StringComparison.OrdinalIgnoreCase)) return;
        var fullPath = Path.Combine(_env.WebRootPath, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
    }
}
