using System.ComponentModel.DataAnnotations;

namespace eStore.Storefront.Email;

/// <summary>SMTP settings for identity messages.</summary>
public sealed class EmailOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Email";

    /// <summary>SMTP server host name.</summary>
    [Required]
    public string SmtpHost { get; set; } = "localhost";

    /// <summary>SMTP server port.</summary>
    [Range(1, 65535)]
    public int SmtpPort { get; set; } = 1025;

    /// <summary>Sender address shown on identity messages.</summary>
    [Required]
    [EmailAddress]
    public string From { get; set; } = "no-reply@estore.local";

    /// <summary>SMTP operation timeout, in milliseconds.</summary>
    [Range(1, 120000)]
    public int TimeoutMilliseconds { get; set; } = 10000;
}
