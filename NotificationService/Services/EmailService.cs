using NotificationService.Interfaces;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;

namespace NotificationService.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;   
        }

        public async Task SendAsync(string to, string subject, string body, CancellationToken token)
        {
            var message = new MimeMessage();
            var builder = new BodyBuilder();

            message.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            
            builder.HtmlBody = body;
            message.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            try
            {
                _logger.LogInformation($"Sending email to {to} with subject {subject}", to, subject);

                await smtp.ConnectAsync(_settings.Host, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls, token);
                await smtp.AuthenticateAsync(_settings.Email, _settings.Password, token);

                await smtp.SendAsync(message, token);

                _logger.LogInformation("Email sent successfully to {To}", to);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}. Error: {Message}", to, ex.Message);
                throw;
            }
            finally
            {
                await smtp.DisconnectAsync(true, token);
            }
        }
    }
}
