using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService;
using NotificationService.Interfaces;
using NotificationService.Services;
using Org.BouncyCastle.Crypto.Macs;

namespace NotificationServiceTests
{
    public class EmailTests
    {
        private IEmailService _notificationService;

        [SetUp]
        public void Setup()
        {
            using var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddConsole();
                builder.SetMinimumLevel(LogLevel.Information);
            });

            var logger = loggerFactory.CreateLogger<EmailService>();

            EmailSettings settings = new()
            {
                Email = "rasalgulrasalgul7@gmail.com",
                Password = "liah fssi fuel fgkw",
                Host = "smtp.gmail.com",
                Port = 587, 
                DisplayName = "WebStore Notification"
            };

            var options = Options.Create(settings);

            _notificationService = new EmailService(options, logger);
        }

        [Test]
        public async Task TestSend_ShouldSend()
        {
            var to = "rasalgulrasalgul7@gmail.com";
            var subject = "WebStore Notification";
            var body = "Greetings from WebStore";

            Assert.DoesNotThrowAsync(async () =>
            await _notificationService.SendAsync(to, subject, body, CancellationToken.None));
        }
    }
}
