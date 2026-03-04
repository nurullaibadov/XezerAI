using MailKit.Net.Smtp;
using MimeKit;

namespace XezerAI.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                _config["EmailSettings:SenderName"],
                _config["EmailSettings:SenderEmail"]
            ));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = htmlBody };
            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(
                _config["EmailSettings:SmtpServer"],
                int.Parse(_config["EmailSettings:SmtpPort"]!),
                false
            );
            await client.AuthenticateAsync(
                _config["EmailSettings:SenderEmail"],
                _config["EmailSettings:SenderPassword"]
            );
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink)
        {
            string html = $@"
            <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;background:#0a0a0a;color:#fff;padding:40px;border-radius:16px;'>
                <h1 style='color:#6366f1;font-size:28px;'>🔐 XezerAI</h1>
                <h2>Şifrəni Sıfırla</h2>
                <p>Şifrənizi sıfırlamaq üçün aşağıdakı düyməyə klikləyin:</p>
                <a href='{resetLink}' style='display:inline-block;background:#6366f1;color:#fff;padding:14px 28px;border-radius:8px;text-decoration:none;font-weight:bold;margin:20px 0;'>Şifrəni Sıfırla</a>
                <p style='color:#666;font-size:13px;'>Bu link 1 saat ərzində etibarlıdır. Siz bu sorğunu göndərməmişsinizsə, lütfən bu emaili nəzərə almayın.</p>
                <hr style='border-color:#333;margin:30px 0;'/>
                <p style='color:#444;font-size:12px;'>© 2024 XezerAI — Ən ağıllı süni intellekt</p>
            </div>";

            await SendEmailAsync(toEmail, "XezerAI — Şifrə Sıfırlama", html);
        }
    }
}
