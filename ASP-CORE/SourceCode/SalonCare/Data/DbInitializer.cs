using Microsoft.EntityFrameworkCore;
using SalonCare.Models;

namespace SalonCare.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (!await db.Database.CanConnectAsync()) return;
        if (await db.Categories.AnyAsync()) return;

        var categories = new List<Category>
        {
            new() { Name = "Chăm sóc tóc", Description = "Dầu gội, dầu xả và sản phẩm dưỡng tóc." },
            new() { Name = "Thiết bị salon", Description = "Máy móc chuyên dụng cho salon." },
            new() { Name = "Dụng cụ tạo kiểu", Description = "Dụng cụ hỗ trợ tạo kiểu tóc." }
        };
        db.Categories.AddRange(categories);
        await db.SaveChangesAsync();

        db.Products.AddRange(
            new Product { Name = "Dầu gội phục hồi SalonCare", Description = "Làm sạch dịu nhẹ, hỗ trợ tóc khô xơ và hư tổn.", Price = 189000, Stock = 40, CategoryId = categories[0].Id, IsFeatured = true },
            new Product { Name = "Kem ủ tóc dưỡng ẩm", Description = "Bổ sung độ ẩm, giúp tóc mềm mượt và dễ chải.", Price = 249000, Stock = 25, CategoryId = categories[0].Id, IsFeatured = true },
            new Product { Name = "Tinh dầu dưỡng tóc", Description = "Dưỡng phần thân và ngọn tóc, hạn chế xơ rối.", Price = 159000, Stock = 32, CategoryId = categories[0].Id },
            new Product { Name = "Máy sấy tóc chuyên nghiệp", Description = "Máy sấy công suất cao, phù hợp sử dụng tại salon.", Price = 890000, Stock = 12, CategoryId = categories[1].Id, IsFeatured = true },
            new Product { Name = "Máy hấp tóc mini", Description = "Thiết bị hỗ trợ quy trình chăm sóc tóc tại salon.", Price = 1250000, Stock = 8, CategoryId = categories[1].Id },
            new Product { Name = "Lược tròn tạo kiểu", Description = "Lược tròn hỗ trợ sấy phồng và tạo kiểu tóc.", Price = 99000, Stock = 60, CategoryId = categories[2].Id }
        );
        await db.SaveChangesAsync();
    }
}
