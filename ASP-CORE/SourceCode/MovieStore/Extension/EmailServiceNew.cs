using System.Net;
using System.Net.Mail;
namespace MovieStore.Extension;
public class EmailServiceNew
{
    public static async Task<bool> SendMailGoogleSmtp(string from, string to, string subject,
        string body, string gmailSend, string gmailPassword)
    {
        if (string.IsNullOrWhiteSpace(gmailSend) || string.IsNullOrWhiteSpace(gmailPassword)
            || string.IsNullOrWhiteSpace(to)) return false;
        try
        {
            using var client = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(gmailSend, gmailPassword),
                EnableSsl = true
            };
            using var message = new MailMessage(from, to, subject, body)
            {
                BodyEncoding = System.Text.Encoding.UTF8,
                SubjectEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true
            };
            await client.SendMailAsync(message);
            return true;
        }
        catch { return false; }
    }
}
