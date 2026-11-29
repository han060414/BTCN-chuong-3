using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SalonCare.Models;

namespace SalonCare.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<ShippingDetail> ShippingDetails => Set<ShippingDetail>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Product>().Property(x => x.Price).HasColumnType("decimal(18,2)");
        b.Entity<Order>().Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
        b.Entity<OrderItem>().Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
        b.Entity<Product>().HasOne(x => x.Category).WithMany(x => x.Products)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<OrderItem>().HasOne(x => x.Product).WithMany()
            .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Order>().HasOne(x => x.ShippingDetail).WithOne(x => x.Order)
            .HasForeignKey<ShippingDetail>(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
