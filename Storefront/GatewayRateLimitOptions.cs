using System.ComponentModel.DataAnnotations;

namespace eStore.Storefront;

/// <summary>Configurable per-instance request limits for the gateway.</summary>
public sealed class GatewayRateLimitOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Gateway:RateLimit";

    /// <summary>Maximum requests accepted during each window.</summary>
    [Range(1, 100000)]
    public int PermitLimit { get; set; } = 120;

    /// <summary>Rate-limit window duration, in seconds.</summary>
    [Range(1, 3600)]
    public int WindowSeconds { get; set; } = 60;

    /// <summary>Maximum requests queued while a window is full.</summary>
    [Range(0, 10000)]
    public int QueueLimit { get; set; }
}
