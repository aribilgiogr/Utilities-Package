using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Utilities.Helpers
{
    // appsettings.json tarafından doldurulacak.
    public class EmailSettings
    {
        public string Host { get; set; } = null!;
        public int Port { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class EmailSender(IOptions<EmailSettings> options) : IEmailSender
    {
        private readonly EmailSettings settings = options.Value;
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            using (var client = new SmtpClient(settings.Host, settings.Port))
            {
                client.Credentials = new NetworkCredential(settings.Username, settings.Password);
                client.EnableSsl = true;
                var mailMessage = new MailMessage(settings.Username, email, subject, htmlMessage)
                {
                    IsBodyHtml = true
                };
                await client.SendMailAsync(mailMessage);
            }
        }
    }
}
