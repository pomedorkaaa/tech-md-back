using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
using tech_md_back.BusinessLogic.Structure;

namespace tech_md_back.BusinessLogic.Core.Notification
{
    public class EmailActions
    {
        protected readonly EmailOptions _options;
        protected readonly ILogger _logger;

        public EmailActions(IOptions<EmailOptions> options, ILogger logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        protected async System.Threading.Tasks.Task ExecuteSendEmailAsyncAction(string to, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(to))
            {
                _logger.LogWarning("EmailService: recipient is empty, skipping.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.Username))
            {
                _logger.LogWarning(
                    "[EmailService] SMTP not configured. Would have sent to {To} | Subject: {Subject}",
                    to, subject);
                return;
            }

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_options.FromName, _options.FromAddress));
                message.To.Add(MailboxAddress.Parse(to));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = body };

                using var client = new SmtpClient();

                // Port 587 = STARTTLS, Port 465 = implicit SSL
                var secureOption = _options.Port == 465
                    ? SecureSocketOptions.SslOnConnect
                    : SecureSocketOptions.StartTls;

                await client.ConnectAsync(_options.Host, _options.Port, secureOption);
                await client.AuthenticateAsync(_options.Username, _options.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                _logger.LogInformation("[EmailService] Sent to {To} | Subject: {Subject}", to, subject);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EmailService] FAILED to send to {To} | Subject: {Subject}", to, subject);
                // Don't rethrow — email failure should not break the request.
            }
        }
    }
}
