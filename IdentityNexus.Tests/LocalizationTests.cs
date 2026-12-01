using System.Reflection;
using IdentityNexus.Services;
using IdentityNexus.Services.Localization;
using Localize;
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
    public void Culture_packs_translate_every_invariant_key()
    {
        var invariant = new LanguagePackInvariant().LocalizedStrings;
        string[] cultures =
        [
            "ar", "de-AT", "de-DE", "en", "es-ES", "es-MX", "fr-CA", "fr-FR", "he", "hi", "id", "it",
            "ja", "ko", "nl", "pl", "pt-BR", "pt-PT", "ru", "sv", "tr", "vi", "zh-Hans", "zh-Hant",
        ];

        var packs = typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type != typeof(LanguagePackInvariant) && type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .ToArray();

        Assert.Equal(cultures.OrderBy(culture => culture, StringComparer.Ordinal), packs.Select(pack => pack.CultureCode).OrderBy(culture => culture, StringComparer.Ordinal));

        foreach (var pack in packs)
        {
            Assert.Equal(invariant.Count, pack.LocalizedStrings.Count);
            foreach (var (key, english) in invariant)
            {
                Assert.True(pack.LocalizedStrings.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), $"{pack.CultureCode} {key}");
                Assert.Equal(english.Contains("{0}", StringComparison.Ordinal), value!.Contains("{0}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{1}", StringComparison.Ordinal), value.Contains("{1}", StringComparison.Ordinal));
            }
        }

        string users = IdentityNexusStrings.Nav.Users;
        Assert.NotEqual(invariant[users], Pack("fr-FR")[users]);
        Assert.NotEqual(Pack("fr-FR")[IdentityNexusStrings.Common.Save], Pack("fr-CA")[IdentityNexusStrings.Common.Save]);
        Assert.NotEqual(Pack("de-DE")[IdentityNexusStrings.User.Password], Pack("de-AT")[IdentityNexusStrings.User.Password]);
        Assert.NotEqual(Pack("es-ES")[IdentityNexusStrings.User.Email], Pack("es-MX")[IdentityNexusStrings.User.Email]);
        Assert.NotEqual(Pack("pt-BR")[IdentityNexusStrings.User.Password], Pack("pt-PT")[IdentityNexusStrings.User.Password]);
        Assert.NotEqual(Pack("zh-Hans")[users], Pack("zh-Hant")[users]);
    }

    private static IDictionary<string, string> Pack(string culture) =>
        typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .Single(pack => pack.CultureCode == culture)
            .LocalizedStrings;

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