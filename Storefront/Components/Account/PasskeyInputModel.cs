namespace eStore.Storefront.Components.Account;

/// <summary>Input generated for passkey authentication actions.</summary>
public class PasskeyInputModel
{
    /// <summary>Serialized credential supplied by the browser.</summary>
    public string? CredentialJson { get; set; }

    /// <summary>Browser-reported passkey operation error.</summary>
    public string? Error { get; set; }
}
