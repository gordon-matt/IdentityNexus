using Heroicsoft.NetForge.Components.Navigation;
using IdentityNexus.Services.Localization;
using Localize;
using Microsoft.Extensions.Localization;

namespace IdentityNexus;

/// <summary>Puts the management pages on the host menu. The host places them with <c>AddIdentityNexus()</c>.</summary>
public sealed class IdentityNexusMenuContributor(IOptions<IdentityNexusOptions> options) : INetForgeMenuContributor
{
    private readonly IStringLocalizer T = new LanguagePackLocalizer([]);

    /// <summary>The contributor name passed to <c>AddContributor</c>. The value is <c>IdentityNexus</c>.</summary>
    public string Name => "IdentityNexus";

    /// <summary>The menu used when the host does not place this contributor. The value is <c>Membership</c>.</summary>
    public string DefaultMenu => "Membership";

    /// <summary>
    /// Adds an Identity submenu whose children are Overview, Users, and Roles under <see cref="IdentityNexusOptions.BasePath"/>.
    /// </summary>
    /// <param name="group">The menu group that receives the submenu.</param>
    /// <param name="configure">
    /// Adjusts the parent item after its icon is set. <see langword="null"/> leaves the title Identity and the users icon.
    /// The child pages are not passed to this callback.
    /// </param>
    /// <remarks>
    /// Overview uses the mount path and matches every page under it. Users and Roles use <c>/users</c> and <c>/roles</c>
    /// under that path. A trailing slash on the mount path is removed.
    /// </remarks>
    public void Contribute(INetForgeMenuGroupBuilder group, Action<NetForgeMenuItemOptions>? configure)
    {
        string root = options.Value.BasePath.TrimEnd('/');
        // The shared menu is built once, so these titles stay the invariant English.
        // The pages themselves follow the request culture.
        group.AddSubmenu(
            T[IdentityNexusStrings.Nav.Identity],
            children =>
            {
                children.AddCustom(item =>
                {
                    item.Title = T[IdentityNexusStrings.Nav.Overview];
                    item.Icon = "layout";
                    item.Url = root;
                    item.MatchAll = true;
                });
                children.AddCustom(item =>
                {
                    item.Title = T[IdentityNexusStrings.Nav.Users];
                    item.Icon = "users";
                    item.Url = root + "/users";
                });
                children.AddCustom(item =>
                {
                    item.Title = T[IdentityNexusStrings.Nav.Roles];
                    item.Icon = "shield";
                    item.Url = root + "/roles";
                });
            },
            item =>
            {
                item.Icon = "users";
                configure?.Invoke(item);
            });
    }
}

/// <summary>Places the IdentityNexus contributor. The host can retitle the parent; the child pages stay.</summary>
public static class IdentityNexusMenuExtensions
{
    extension(INetForgeMenuGroupBuilder menu)
    {
        /// <summary>
        /// Adds the IdentityNexus contributor to this group. The callback can retitle the parent; the child pages stay.
        /// </summary>
        /// <param name="configure">Adjusts the parent menu item. <see langword="null"/> keeps the title Identity and the users icon.</param>
        /// <returns>The same menu group.</returns>
        public INetForgeMenuGroupBuilder AddIdentityNexus(Action<NetForgeMenuItemOptions>? configure = null) =>
            menu.AddContributor("IdentityNexus", configure);
    }
}