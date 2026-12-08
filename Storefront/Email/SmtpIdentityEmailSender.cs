using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using eStore.Storefront.Data;

namespace eStore.Storefront.Email;

/// <summary>Sends ASP.NET Core Identity messages through the configured SMTP relay.</summary>
public sealed class SmtpIdentityEmailSender(IOptions<EmailOptions> options) : IEmailSender<ApplicationUser>
{
    private readonly EmailOptions settings = options.Value;

    /// <inheritdoc />
    public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink) =>
        SendAsync(email, "Confirm your eStore account",
            $"<p>Confirm your account by <a href=\"{WebUtility.HtmlEncode(confirmationLink)}\">following this link</a>.</p>");

    /// <inheritdoc />
    public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink) =>
        SendAsync(email, "Reset your eStore password",
            $"<p>Reset your password by <a href=\"{WebUtility.HtmlEncode(resetLink)}\">following this link</a>.</p>");

    /// <inheritdoc />
    public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode) =>
        SendAsync(email, "Reset your eStore password",
            $"<p>Use this code to reset your password: <strong>{WebUtility.HtmlEncode(resetCode)}</strong></p>");

    private async Task SendAsync(string recipient, string subject, string htmlBody)
    {
        using SmtpClient client = new(settings.SmtpHost, settings.SmtpPort)
        {
            Timeout = settings.TimeoutMilliseconds
        };
        using MailMessage message = new(settings.From, recipient, subject, htmlBody)
        {
            IsBodyHtml = true
        };

        await client.SendMailAsync(message);
    }
}
