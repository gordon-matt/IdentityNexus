using Localize;

namespace IdentityNexus.Demo;

/// <summary>English text for the demo host. The management UI has its own pack.</summary>
[LocalizePack]
public sealed class DemoLanguagePack : ILanguagePack
{
    /// <summary>The invariant demo strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [Title] = "Sign in",
        [Email] = "Email",
        [Password] = "Password",
        [Rejected] = "Those credentials were not accepted.",
        [DemoAccount] = "Demo account: {0} / {1}",
        [Department] = "Department",
        [None] = "None",
        [SavedWithUser] = "Saved with the rest of the user.",
        [SavedWithRole] = "Saved with the rest of the role.",
    };

    /// <summary>Catalog key for the sign-in title.</summary>
    public const string Title = "IdentityNexus.Demo/Login.Title";

    /// <summary>Catalog key for the email field.</summary>
    public const string Email = "IdentityNexus.Demo/Login.Email";

    /// <summary>Catalog key for the password field.</summary>
    public const string Password = "IdentityNexus.Demo/Login.Password";

    /// <summary>Catalog key for a rejected sign-in.</summary>
    public const string Rejected = "IdentityNexus.Demo/Login.Rejected";

    /// <summary>Catalog key for the seeded account hint. The text has <c>{0}</c> and <c>{1}</c>.</summary>
    public const string DemoAccount = "IdentityNexus.Demo/Login.DemoAccount";

    /// <summary>Catalog key for the department field.</summary>
    public const string Department = "IdentityNexus.Demo/Department.Label";

    /// <summary>Catalog key for an empty department.</summary>
    public const string None = "IdentityNexus.Demo/Department.None";

    /// <summary>Catalog key for the user hint.</summary>
    public const string SavedWithUser = "IdentityNexus.Demo/Department.SavedWithUser";

    /// <summary>Catalog key for the role hint.</summary>
    public const string SavedWithRole = "IdentityNexus.Demo/Department.SavedWithRole";

    /// <inheritdoc />
    public string? CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);
}