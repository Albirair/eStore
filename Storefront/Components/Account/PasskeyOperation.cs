namespace eStore.Storefront.Components.Account;

/// <summary>Passkey operation requested by an account form.</summary>
public enum PasskeyOperation
{
    /// <summary>Creates a new passkey for the current account.</summary>
    Create = 0,

    /// <summary>Authenticates using an existing passkey.</summary>
    Request = 1,
}
