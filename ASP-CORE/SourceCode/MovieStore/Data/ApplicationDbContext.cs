using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieStore.Models;

namespace MovieStore.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<HoaDon> HoaDons { get; set; }
    public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    public DbSet<ShippingDetail> ShippingDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Movie>().Property(x => x.Price).HasColumnType("decimal(18,2)");
        b.Entity<HoaDon>().Property(x => x.TongTien).HasColumnType("decimal(18,2)");
        b.Entity<Movie>().HasOne(x => x.GenreObj).WithMany(x => x.Movies).HasForeignKey(x => x.GenreID).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ChiTietHoaDon>().HasOne(x => x.HoaDonObj).WithMany(x => x.ChiTietHoaDons).HasForeignKey(x => x.MaHoaDon);
        b.Entity<ChiTietHoaDon>().HasOne(x => x.MovieObj).WithMany().HasForeignKey(x => x.MaMovie).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ShippingDetail>().HasOne(x => x.HoaDonObj).WithOne().HasForeignKey<ShippingDetail>(x => x.MaHoaDon).OnDelete(DeleteBehavior.Cascade);
    }
}
