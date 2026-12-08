using eStore.Storefront.Validation;
namespace eStore.Storefront.Tests;
/// <summary>Checks email address validation at the account boundary.</summary>
public sealed class EmailValidationTests
{
    /// <summary>Accepts valid email addr-spec values.</summary>
    [Theory]
    [InlineData("customer@example.com")]
    [InlineData("customer+orders@example.co.uk")]
    public void IsValidAcceptsRfcAddress(string email)
    {
        Assert.True(Rfc5322EmailAddress.IsValid(email));
        Assert.True(new Rfc5322EmailAddressAttribute().IsValid(email));
    }

    /// <summary>Rejects malformed values and display-name forms.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("missing-at.example.com")]
    [InlineData("customer@@example.com")]
    [InlineData("Customer <customer@example.com>")]
    public void IsValidRejectsMalformedOrDisplayNameAddress(string email)
    {
        Assert.False(Rfc5322EmailAddress.IsValid(email));
        Assert.False(new Rfc5322EmailAddressAttribute().IsValid(email));
    }
}
