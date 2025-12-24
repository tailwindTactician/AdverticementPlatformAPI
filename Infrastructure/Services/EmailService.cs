using Domain.Dtos;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using MimeKit.Text;

namespace Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IConfiguration configuration,
        ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public void SendEmail(MessageDto message, TextFormat format)
    {
        var emailMessage = CreateEmailMessage(message, format);
        Send(emailMessage);
    }

    private MimeMessage CreateEmailMessage(MessageDto message, TextFormat format)
    {
        var emailMessage = new MimeMessage();

        emailMessage.From.Add(
            new MailboxAddress(
                "mail",
                _configuration["Email:From"]
            ));

        emailMessage.To.AddRange(message.To);
        emailMessage.Subject = message.Subject;
        emailMessage.Body = new TextPart(format)
        {
            Text = message.Content
        };

        return emailMessage;
    }

    private void Send(MimeMessage mailMessage)
    {
        using var client = new SmtpClient();

        client.Connect(
            _configuration["Email:SmtpServer"],
            int.Parse(_configuration["Email:Port"]),
            true);

        client.Authenticate(
            _configuration["Email:UserName"],
            _configuration["Email:Password"]);

        client.Send(mailMessage);
        client.Disconnect(true);
    }
}