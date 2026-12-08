using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Salons_Project.Application.Common.Interfaces;

namespace Salons_Project.Infrastructure.Smtp;

public class SmtpService : ISmtpService
{
    private readonly IConfiguration _config;
    private readonly ILogger<SmtpService> _log;

    public SmtpService(IConfiguration config, ILogger<SmtpService> log)
    {
        _config = config;
        _log = log;
    }

    public async Task SendEmail(string subject, string body, string email)
    {
        if (!_config.GetValue("Email:Enabled", true))
        {
            _log.LogWarning("E-mail sending is off (Email:Enabled=false). Not sent to {To}: {Subject}", email, subject);
            return;
        }

        var smtp = _config.GetSection("Smtp");
        var from = smtp["Email"];
        var password = smtp["Password"];
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Smtp:Email and Smtp:Password must be set in configuration.");

        using var mail = new MailMessage();
        mail.From = new MailAddress(from, smtp["FromName"] ?? "Rames Davarkmevt");
        mail.IsBodyHtml = true;
        mail.Subject = subject;
        mail.To.Add(email);
        mail.Body = body;

        using var client = new SmtpClient(smtp["Host"] ?? "smtp.gmail.com")
        {
            Port = smtp.GetValue("Port", 587),
            EnableSsl = true,
            Credentials = new NetworkCredential(from, password),
        };

        await client.SendMailAsync(mail);
    }
}