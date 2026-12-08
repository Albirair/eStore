using System.ComponentModel.DataAnnotations;

namespace eStore.Storefront;

/// <summary>Filesystem location for the shared ASP.NET Core data-protection key ring.</summary>
public sealed class DataProtectionKeyRingOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "DataProtection";

    /// <summary>Shared path mounted by all gateway replicas.</summary>
    [Required]
    public string KeyRingPath { get; set; } = Path.Combine(AppContext.BaseDirectory, "keys");
}
