using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Infrastructure.Configurations;

namespace TABIBK.Infrastructure.Services;

public sealed class EmailService(IOptions<EmailSettings> options, IHostEnvironment environment) : IEmailService
{
    public async Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        var pickup = environment.IsDevelopment() && !string.IsNullOrWhiteSpace(settings.PickupDirectory)
            ? Path.GetFullPath(settings.PickupDirectory, environment.ContentRootPath)
            : null;
        var from = pickup is not null && string.IsNullOrWhiteSpace(settings.Email)
            ? "no-reply@tabibk.test"
            : settings.Email;

        using var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(from));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = subject;
        email.Body = new TextPart("html") { Text = body };

        if (pickup is not null)
        {
            var webRoot = Path.GetFullPath("wwwroot", environment.ContentRootPath);
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (Path.TrimEndingDirectorySeparator(pickup).Equals(webRoot, comparison) ||
                pickup.StartsWith(webRoot + Path.DirectorySeparatorChar, comparison))
            {
                throw new InvalidOperationException("The development email pickup directory must be outside wwwroot.");
            }

            Directory.CreateDirectory(pickup);
            var messagePath = Path.Combine(pickup, $"{Guid.NewGuid():N}.eml");
            await email.WriteToAsync(messagePath, cancellationToken);
            return;
        }

        using var smtp = new SmtpClient { Timeout = 12_000 };
        await smtp.ConnectAsync(settings.Host, settings.Port, SecureSocketOptions.StartTls, cancellationToken);
        await smtp.AuthenticateAsync(settings.Email, settings.Password, cancellationToken);
        await smtp.SendAsync(email, cancellationToken);
        await smtp.DisconnectAsync(true, cancellationToken);
    }
}
