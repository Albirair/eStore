using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace eStore.Storefront.Validation;

/// <summary>Validates an addr-spec address with the .NET RFC 5322 mail-address parser.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class Rfc5322EmailAddressAttribute : ValidationAttribute
{
    /// <inheritdoc />
    public override bool IsValid(object? value)
    {
        if (value is not string address || string.IsNullOrWhiteSpace(address))
        {
            return false;
        }

        return Rfc5322EmailAddress.IsValid(address);
    }
}

/// <summary>Provides the email-address check used by UI and server validation.</summary>
public static class Rfc5322EmailAddress
{
    /// <summary>Returns whether the input parses as a single RFC 5322 addr-spec.</summary>
    public static bool IsValid(string address)
    {
        return MailAddress.TryCreate(address, out MailAddress? parsed)
            && parsed is not null
            && parsed.Address.Equals(address, StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrEmpty(parsed.DisplayName);
    }
}
