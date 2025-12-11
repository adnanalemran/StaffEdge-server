using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(EmailDto emailDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var emailSettings = _configuration.GetSection("Email");
                var smtpHost = emailSettings["SmtpHost"] ?? "smtp.gmail.com";
                var smtpPort = int.Parse(emailSettings["SmtpPort"] ?? "587");
                var smtpUsername = emailSettings["SmtpUsername"] ?? throw new InvalidOperationException("Email:SmtpUsername is not configured");
                var smtpPassword = emailSettings["SmtpPassword"] ?? throw new InvalidOperationException("Email:SmtpPassword is not configured");
                var fromEmail = emailSettings["FromEmail"] ?? smtpUsername;
                var fromName = emailSettings["FromName"] ?? "ServerSide";

                // Create email message
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromName, fromEmail));
                message.To.Add(new MailboxAddress(emailDto.To, emailDto.To));
                message.Subject = emailDto.Subject;

                // Create body
                var bodyBuilder = new BodyBuilder();
                if (emailDto.IsHtml)
                {
                    bodyBuilder.HtmlBody = emailDto.Body;
                }
                else
                {
                    bodyBuilder.TextBody = emailDto.Body;
                }

                message.Body = bodyBuilder.ToMessageBody();

                // Send email using SMTP
                using var client = new SmtpClient();
                await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls, cancellationToken);
                await client.AuthenticateAsync(smtpUsername, smtpPassword, cancellationToken);
                await client.SendAsync(message, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                _logger.LogInformation("Email sent successfully to {To}", emailDto.To);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}", emailDto.To);
                return false;
            }
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
        {
            var emailDto = new EmailDto
            {
                To = to,
                Subject = subject,
                Body = body,
                IsHtml = isHtml
            };

            return await SendEmailAsync(emailDto, cancellationToken);
        }
    }
}

