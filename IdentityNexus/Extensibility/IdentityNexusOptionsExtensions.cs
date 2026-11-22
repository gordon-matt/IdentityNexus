using IdentityNexus.Services.Extensibility;

namespace IdentityNexus.Extensibility;

/// <summary>Adds host editor tabs and hides the claim types those tabs own.</summary>
public static class IdentityNexusOptionsExtensions
{
    extension(IdentityNexusOptions options)
    {
        /// <summary>Adds a tab to the user editor.</summary>
        /// <typeparam name="TSection">The component shown in the tab.</typeparam>
        /// <param name="title">The tab label. It is trimmed.</param>
        /// <param name="managedClaimTypes">
        /// Claim types the section edits. Blank entries are ignored. The rest are trimmed and hidden from the generic Claims list,
        /// and saving a user does not change them.
        /// </param>
        /// <returns>The same options.</returns>
        /// <exception cref="ArgumentException"><paramref name="title"/> is <see langword="null"/> or whitespace.</exception>
        public IdentityNexusOptions AddUserSection<TSection>(string title, params string[] managedClaimTypes)
            where TSection : IdentityNexusSection
        {
            options.UserSections.Add(new EditorSection(RequireTitle(title), typeof(TSection)));
            ManageClaimTypes(options, managedClaimTypes);
            return options;
        }

        /// <summary>Adds a tab to the role editor.</summary>
        /// <typeparam name="TSection">The component shown in the tab.</typeparam>
        /// <param name="title">The tab label. It is trimmed.</param>
        /// <param name="managedClaimTypes">
        /// Claim types the section edits. Blank entries are ignored. The rest are trimmed and hidden from the generic Claims list,
        /// and saving a role does not change them.
        /// </param>
        /// <returns>The same options.</returns>
        /// <exception cref="ArgumentException"><paramref name="title"/> is <see langword="null"/> or whitespace.</exception>
        public IdentityNexusOptions AddRoleSection<TSection>(string title, params string[] managedClaimTypes)
            where TSection : IdentityNexusSection
        {
            options.RoleSections.Add(new EditorSection(RequireTitle(title), typeof(TSection)));
            ManageClaimTypes(options, managedClaimTypes);
            return options;
        }
    }

    private static void ManageClaimTypes(IdentityNexusOptions options, string[] claimTypes)
    {
        foreach (string type in claimTypes.Where(type => !string.IsNullOrWhiteSpace(type)))
        {
            options.ManagedClaimTypes.Add(type.Trim());
        }
    }

    private static string RequireTitle(string title) =>
        string.IsNullOrWhiteSpace(title)
            ? throw new ArgumentException("A section needs a title for its tab.", nameof(title))
            : title.Trim();
}