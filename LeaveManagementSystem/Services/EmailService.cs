using LeaveManagementSystem.Services;
using LeaveManagementSystem.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

public class EmailService : IEmailService
{
    private readonly EmailSettings _s;
    public EmailService(IOptions<EmailSettings> options) => _s = options.Value;

    public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
    {
        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress(_s.SenderName, _s.SenderEmail));
        msg.To.Add(MailboxAddress.Parse(toEmail));
        msg.Subject = subject;
        msg.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_s.Host, _s.Port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_s.SenderEmail, _s.Password);
        await smtp.SendAsync(msg);
        await smtp.DisconnectAsync(true);
    }
}
