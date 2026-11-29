using System.Net;
using System.Net.Mail;
using System.Text;
using SalonCare.Models;

namespace SalonCare.Services;

public class OrderEmailService(IConfiguration config, ILogger<OrderEmailService> logger)
{
    public async Task<bool> SendAsync(Order order)
    {
        var address = config["Email:Address"];
        var password = config["Email:AppPassword"];
        var recipient = order.ShippingDetail?.Email;
        if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(recipient))
        {
            logger.LogInformation("Chưa cấu hình SMTP; đơn {OrderCode} vẫn được lưu.", order.OrderCode);
            return false;
        }

        var body = new StringBuilder("<h2>SalonCare - Xác nhận đơn hàng</h2>")
            .Append($"<p>Mã đơn hàng: <b>{WebUtility.HtmlEncode(order.OrderCode)}</b></p><ul>");
        foreach (var item in order.Items)
            body.Append($"<li>{WebUtility.HtmlEncode(item.ProductName)}: {item.Quantity} x {item.UnitPrice:N0} VNĐ</li>");
        body.Append($"</ul><p><b>Tổng cộng: {order.TotalAmount:N0} VNĐ</b></p>");
        try
        {
            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(address, password),
                EnableSsl = true
            };
            using var message = new MailMessage(address, recipient)
            {
                Subject = $"SalonCare - Đơn hàng {order.OrderCode}",
                Body = body.ToString(),
                IsBodyHtml = true,
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8
            };
            await client.SendMailAsync(message);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Không gửi email được; đơn {OrderCode} đã được lưu.", order.OrderCode);
            return false;
        }
    }
}
