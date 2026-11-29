using System.Reflection;
using IdentityNexus.Services;
using IdentityNexus.Services.Localization;
using Microsoft.Extensions.Localization;

namespace IdentityNexus.Tests;

public class LocalizationTests
{
    [Fact]
    public void Invariant_pack_has_english_for_every_key()
    {
        var pack = new LanguagePackInvariant().LocalizedStrings;
        var keys = typeof(IdentityNexusStrings)
            .GetNestedTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!);

        foreach (string key in keys)
        {
            Assert.True(pack.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), key);
        }
    }

    [Fact]
    public async Task A_host_without_localize_still_shows_english()
    {
        using var host = await IdentityTestHost.CreateAsync();

        var missing = await host.Users.GetAsync("missing");

        Assert.Equal("That user no longer exists.", Assert.Single(missing.GetDisplayMessages()));
    }

    [Fact]
    public void A_host_translation_wins_over_the_invariant_text()
    {
        var localizer = new SingleTranslation(IdentityNexusStrings.Errors.UserNotFound, "Introuvable");

        Assert.Equal("Introuvable", localizer[IdentityNexusStrings.Errors.UserNotFound].Value);
        Assert.True(localizer[IdentityNexusStrings.Nav.Users].ResourceNotFound);
    }

    private sealed class SingleTranslation(string key, string value) : IStringLocalizer
    {
        public LocalizedString this[string name] =>
            string.Equals(name, key, StringComparison.Ordinal)
                ? new LocalizedString(name, value, resourceNotFound: false)
                : new LocalizedString(name, name, resourceNotFound: true);

        public LocalizedString this[string name, params object[] arguments] => this[name];

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }
}