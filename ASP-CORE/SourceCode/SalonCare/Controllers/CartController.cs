using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonCare.Data;
using SalonCare.Extensions;
using SalonCare.Models;
using SalonCare.Services;

namespace SalonCare.Controllers;

public class CartController(ApplicationDbContext db, OrderEmailService emailService) : Controller
{
    private const string Key = "SalonCare.Cart";
    private List<CartLine> Cart => HttpContext.Session.GetObject<List<CartLine>>(Key) ?? [];
    private void Save(List<CartLine> cart) => HttpContext.Session.SetObject(Key, cart);

    public IActionResult Index() => View(Cart);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await db.Products.FindAsync(productId);
        if (product is null || product.Stock < 1)
        {
            TempData["Error"] = "Sản phẩm không tồn tại hoặc đã hết hàng.";
            return RedirectToAction("Index", "Products");
        }
        var cart = Cart;
        var line = cart.FirstOrDefault(x => x.ProductId == productId);
        var amount = Math.Clamp(quantity, 1, product.Stock);
        if (line is null)
            cart.Add(new CartLine { ProductId = product.Id, ProductName = product.Name, ImageUrl = product.ImageUrl, UnitPrice = product.Price, Quantity = amount });
        else
        {
            line.Quantity = Math.Min(line.Quantity + amount, product.Stock);
            line.UnitPrice = product.Price;
            line.ProductName = product.Name;
            line.ImageUrl = product.ImageUrl;
        }
        Save(cart);
        TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var cart = Cart;
        var line = cart.FirstOrDefault(x => x.ProductId == productId);
        if (line is null) return RedirectToAction(nameof(Index));
        if (quantity <= 0) cart.Remove(line);
        else
        {
            var stock = await db.Products.Where(x => x.Id == productId).Select(x => (int?)x.Stock).FirstOrDefaultAsync();
            if (!stock.HasValue) cart.Remove(line);
            else line.Quantity = Math.Clamp(quantity, 1, Math.Max(1, stock.Value));
        }
        Save(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        var cart = Cart;
        cart.RemoveAll(x => x.ProductId == productId);
        Save(cart);
        TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Checkout()
    {
        if (Cart.Count == 0)
        {
            TempData["Error"] = "Giỏ hàng đang trống.";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Cart = Cart;
        return View(new CheckoutViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel input)
    {
        var cart = Cart;
        if (cart.Count == 0) ModelState.AddModelError("", "Giỏ hàng đang trống.");
        var ids = cart.Select(x => x.ProductId).ToList();
        var products = await db.Products.Where(x => ids.Contains(x.Id)).ToDictionaryAsync(x => x.Id);
        foreach (var line in cart)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
                ModelState.AddModelError("", $"Sản phẩm {line.ProductName} không còn tồn tại.");
            else if (line.Quantity > product.Stock)
                ModelState.AddModelError("", $"{product.Name} chỉ còn {product.Stock} sản phẩm.");
        }
        if (!ModelState.IsValid)
        {
            ViewBag.Cart = cart;
            return View(input);
        }

        var order = new Order
        {
            OrderCode = $"SC{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}",
            CreatedAt = DateTime.Now,
            Status = "Chờ xác nhận",
            UserId = User.Identity?.IsAuthenticated == true
                ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value : null,
            TotalAmount = cart.Sum(x => products[x.ProductId].Price * x.Quantity),
            ShippingDetail = new ShippingDetail
            {
                Name = input.FullName, Email = input.Email, Phone = input.Phone,
                Address = input.Address, Notes = input.Notes
            }
        };

        foreach (var line in cart)
        {
            var product = products[line.ProductId];
            order.Items.Add(new OrderItem
            {
                ProductId = product.Id, ProductName = product.Name,
                UnitPrice = product.Price, Quantity = line.Quantity
            });
            product.Stock -= line.Quantity;
        }
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await emailService.SendAsync(order);
        HttpContext.Session.Remove(Key);
        return RedirectToAction(nameof(Completed), new { code = order.OrderCode });
    }

    public async Task<IActionResult> Completed(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return BadRequest();
        var order = await db.Orders.Include(x => x.Items).Include(x => x.ShippingDetail)
            .FirstOrDefaultAsync(x => x.OrderCode == code);
        return order is null ? NotFound() : View(order);
    }
}
