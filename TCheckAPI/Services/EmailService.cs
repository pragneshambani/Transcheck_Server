
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Runtime;
using System.Threading.Tasks;
using TCheckAPI.Interfaces;
using TCheckAPI.Settings;


namespace TCheckAPI.Services
{
    internal class EmailService: INotificationService
    {
        //private readonly string _smtpServer = "smtp.gmail.com"; // Or your SMTP
        //private readonly int _port = 587;
        //private readonly string _senderEmailAddress = "jalpa.ambani.tcheck@gmail.com";
        //private readonly string _password = "pdfp qbho tvxl isez"; // App password, not raw Gmail password
        //private readonly string _appName = "tcheck";
        //private readonly string _senderEmailName = "TCheck Support";
        private readonly SmtpSettings _settings;


        public EmailService(IOptions<SmtpSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task<bool> SendAsync(string to, string subject, string body)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
                message.To.Add(new MailboxAddress("", String.IsNullOrEmpty(to) ? _settings.SenderEmail : to));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = body };

                using var client = new SmtpClient();
                await client.ConnectAsync(_settings.Server, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_settings.SenderEmail, _settings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (System.Exception ex)
            {
                // Log the exception (ex) as needed
                return false;
            }

            return true;
        }

        public async Task<bool> SendWelcomeMessageAsync(string to)
        {
            string subject = "Welcome to TCheck!";
            string body = "<h1>Welcome to TCheck!</h1><p>Thank you for registering with TCheck. We're excited to have you on board!</p><p>If you have any questions or need assistance, feel free to reach out to our support team.</p><p>Best regards,<br/>The TCheck Team</p>";

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
                message.To.Add(new MailboxAddress("", to));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = body };

                using var client = new SmtpClient();
                await client.ConnectAsync(_settings.Server, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_settings.SenderEmail, _settings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (System.Exception ex)
            {
                // Log the exception (ex) as needed
                return false;
            }

            return true;
        }
    }
}