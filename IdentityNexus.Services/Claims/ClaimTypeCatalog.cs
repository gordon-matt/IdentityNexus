using System.Reflection;
using System.Security.Claims;

namespace IdentityNexus.Services.Claims;

/// <summary>Friendly names for the well-known <see cref="ClaimTypes"/> values. Custom types are left as entered.</summary>
public static class ClaimTypeCatalog
{
    // Built in a static constructor so All exists before the name lookup reads it. Field
    // initializers run in source order, and reading All from an earlier initializer throws.
    static ClaimTypeCatalog()
    {
        All = [.. typeof(ClaimTypes)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(field => new ClaimTypeOption(field.Name, (string)field.GetValue(null)!))
            .OrderBy(option => option.Name, StringComparer.Ordinal)];

        NamesByType = All
            .GroupBy(option => option.Type, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Name, StringComparer.Ordinal);
    }

    /// <summary>
    /// Every public field of <see cref="ClaimTypes"/>, ordered by field name.
    /// <see cref="ClaimTypeOption.Name"/> is the field name and <see cref="ClaimTypeOption.Type"/> is the field value.
    /// </summary>
    public static IReadOnlyList<ClaimTypeOption> All { get; }

    private static readonly Dictionary<string, string> NamesByType;

    /// <summary>
    /// Returns the field name for a well-known claim type, or <paramref name="type"/> when it is not in <see cref="All"/>.
    /// </summary>
    /// <param name="type">The claim type to look up.</param>
    /// <returns>The short name, or <paramref name="type"/> itself.</returns>
    /// <remarks>When two fields share a type, the field name that comes first in ordinal order is used.</remarks>
    public static string DisplayName(string type) =>
        NamesByType.TryGetValue(type, out string? name) ? name : type;
}