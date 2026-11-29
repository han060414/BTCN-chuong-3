using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalonCare.Models;

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name = "Tên thể loại")]
    public string Name { get; set; } = "";
    [StringLength(500), Display(Name = "Mô tả")]
    public string? Description { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Product
{
    public int Id { get; set; }
    [Required, StringLength(150), Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = "";
    [Required, StringLength(2000), Display(Name = "Mô tả")]
    public string Description { get; set; } = "";
    [Column(TypeName = "decimal(18,2)"), Range(1000, 1000000000), Display(Name = "Giá bán")]
    public decimal Price { get; set; }
    [Range(0, 100000), Display(Name = "Số lượng tồn")]
    public int Stock { get; set; }
    [Display(Name = "Hình ảnh")]
    public string ImageUrl { get; set; } = "/images/no-image.svg";
    [NotMapped]
    public IFormFile? ImageUpload { get; set; }
    [Required, Display(Name = "Thể loại")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    [Display(Name = "Sản phẩm nổi bật")]
    public bool IsFeatured { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class Order
{
    public int Id { get; set; }
    [StringLength(30)]
    public string OrderCode { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    [StringLength(30)]
    public string Status { get; set; } = "Chờ xác nhận";
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }
    public string? UserId { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ShippingDetail? ShippingDetail { get; set; }
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [StringLength(150)]
    public string ProductName { get; set; } = "";
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
    [Range(1, 10000)]
    public int Quantity { get; set; }
}

public class ShippingDetail
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    [Required, StringLength(120), Display(Name = "Họ và tên")]
    public string Name { get; set; } = "";
    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = "";
    [Required, Phone, StringLength(20), Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = "";
    [Required, StringLength(300), Display(Name = "Địa chỉ giao hàng")]
    public string Address { get; set; } = "";
    [StringLength(500), Display(Name = "Ghi chú")]
    public string? Notes { get; set; }
}

public class CartLine
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string ImageUrl { get; set; } = "/images/no-image.svg";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class ProductListViewModel
{
    public IReadOnlyList<Product> Products { get; set; } = Array.Empty<Product>();
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
}

public class CheckoutViewModel
{
    [Required, StringLength(120), Display(Name = "Họ và tên")]
    public string FullName { get; set; } = "";
    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = "";
    [Required, Phone, StringLength(20), Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = "";
    [Required, StringLength(300), Display(Name = "Địa chỉ giao hàng")]
    public string Address { get; set; } = "";
    [StringLength(500), Display(Name = "Ghi chú")]
    public string? Notes { get; set; }
}
