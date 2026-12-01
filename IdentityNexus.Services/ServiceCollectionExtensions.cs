using IdentityNexus.Services.Extensibility;
using IdentityNexus.Services.Roles;
using IdentityNexus.Services.Users;
using Microsoft.AspNetCore.Components.Authorization;

namespace IdentityNexus.Services;

/// <summary>Registers the user and role services and the observers that hear about their writes.</summary>
public static class ServiceCollectionExtensions
{
    extension<TUser, TRole>(IServiceCollection services)
        where TUser : IdentityUser, new()
        where TRole : IdentityRole, new()
    {
        /// <summary>
        /// Registers the user and role services against the host's existing Identity managers.
        /// The host must already have called <c>AddIdentity</c> (or <c>AddIdentityCore</c> with
        /// roles) for <typeparamref name="TUser"/> and <typeparamref name="TRole"/>.
        /// </summary>
        /// <param name="configure">Sets the mount path, paging, and editor sections. <see langword="null"/> keeps the defaults.</param>
        /// <returns>The same service collection.</returns>
        /// <remarks>
        /// <see cref="IdentityNexusOptions.BasePath"/> is given a leading slash, and a blank path becomes <c>/identity</c>.
        /// A home path that starts with <c>~/</c> loses the tilde. Any other home path that is not an absolute URL
        /// is given a leading slash, and a blank home path is stored as <see langword="null"/>.
        /// A second call does not replace services that are already registered.
        /// <c>AddLocalize(isLibrary: true)</c> supplies the invariant pack when the host has no localizer.
        /// <c>AddLocalize</c> replaces that with the catalog, and a missing key still falls back to the pack.
        /// </remarks>
        public IServiceCollection AddIdentityNexusServices(Action<IdentityNexusOptions>? configure = null)
        {
            services.AddOptions<IdentityNexusOptions>()
                .Configure(options => configure?.Invoke(options))
                .PostConfigure(options =>
                {
                    options.BasePath = NormalizeBasePath(options.BasePath);
                    options.HomePath = NormalizeHomePath(options.HomePath);
                });

            services.AddLocalize(isLibrary: true);
            services.TryAddScoped<AuthenticationStateProvider, AnonymousAuthenticationStateProvider>();
            services.TryAddScoped<IdentityRoleRepository<TRole>>();
            services.TryAddScoped<IRoleRepository>(provider => provider.GetRequiredService<IdentityRoleRepository<TRole>>());
            services.TryAddScoped<IAllowedRoleNames>(provider => provider.GetRequiredService<IdentityRoleRepository<TRole>>());
            services.TryAddScoped<IUserRepository, IdentityUserRepository<TUser>>();
            services.TryAddScoped<IUserService, UserService>();
            services.TryAddScoped<IRoleService, RoleService>();
            services.TryAddScoped<IdentityChangeNotifier>();

            return services;
        }
    }

    /// <summary>
    /// Adds an observer that hears about every user and role IdentityNexus writes. Add as many as needed.
    /// </summary>
    /// <typeparam name="TObserver">The observer type. A second registration of the same type is ignored.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddIdentityNexusObserver<TObserver>(this IServiceCollection services)
        where TObserver : class, IIdentityChangeObserver
    {
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IIdentityChangeObserver, TObserver>());
        return services;
    }

    private static string NormalizeBasePath(string? basePath)
    {
        string trimmed = (basePath ?? string.Empty).Trim().Trim('/');
        return trimmed.Length == 0 ? "/identity" : "/" + trimmed;
    }

    private static string? NormalizeHomePath(string? path)
    {
        path = path?.Trim();
        if (string.IsNullOrEmpty(path))
        {
            return null;
        }

        // The UI's <base href> is its mount path, so a relative URL would stay inside IdentityNexus.
        if (path.StartsWith("~/", StringComparison.Ordinal))
        {
            path = path[1..];
        }

        return path.StartsWith('/') || Uri.TryCreate(path, UriKind.Absolute, out _) ? path : "/" + path;
    }
}