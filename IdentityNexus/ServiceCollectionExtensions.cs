using System.Linq.Expressions;
using Heroicsoft.NetForge.Abstractions.Auth;
using Heroicsoft.NetForge.Components;
using IdentityNexus.Services.Tenancy;
using Localize.Components;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IdentityNexus;

/// <summary>Registers the management UI and the tenant scope for users and roles.</summary>
public static class ServiceCollectionExtensions
{
    extension<TUser, TRole>(IServiceCollection services)
        where TUser : IdentityUser, new()
        where TRole : IdentityRole, new()
    {
        /// <summary>
        /// Registers the management UI and its services. The host must already have registered
        /// Identity for <typeparamref name="TUser"/> and <typeparamref name="TRole"/>, including
        /// an Entity Framework store, then call <c>app.MapIdentityNexus()</c>.
        /// </summary>
        /// <param name="configure">Sets the mount path, paging, and editor sections. <see langword="null"/> keeps the defaults.</param>
        /// <returns>The same service collection.</returns>
        /// <remarks>
        /// Interactive Server components are registered first, so the circuit's authentication state wins over the anonymous fallback.
        /// An authentication provider is registered only when the host has not registered one, and it reports Identity.
        /// </remarks>
        public IServiceCollection AddIdentityNexus(Action<IdentityNexusOptions>? configure = null)
        {
            // Registered first so the circuit's authentication state wins over the anonymous fallback.
            services.AddRazorComponents().AddInteractiveServerComponents();
            // Before AddNetForgeComponents, which otherwise supplies "no sign-in". A host that already
            // chose a mode keeps it. The shell reads ForgeUiOptions for the shared theme key, and a host
            // that also calls AddNetForgeComponents keeps its own key.
            services.TryAddSingleton<IAuthProviderService>(new AuthProviderService(AuthProvider.Identity, null));
            services.AddNetForgeComponents();
            services.AddNetForgeMenuContributor<IdentityNexusMenuContributor>();
            services.AddLocalizeLanguageSwitch();
            services.AddIdentityNexusServices<TUser, TRole>(configure);
            return services;
        }
    }

    /// <summary>
    /// Limits user queries to the current tenant and stamps that id onto users IdentityNexus creates.
    /// <see cref="TenantKey{TKey}.None"/> leaves the users unscoped.
    /// </summary>
    /// <typeparam name="TUser">The Identity user type.</typeparam>
    /// <typeparam name="TKey">The type of the tenant id property.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <param name="tenantId">The writable property that stores the tenant id.</param>
    /// <param name="currentTenantId">Reads the tenant for the current request. It is called again for each query and create.</param>
    /// <returns>The same service collection.</returns>
    /// <exception cref="ArgumentException"><paramref name="tenantId"/> is not a writable property.</exception>
    public static IServiceCollection ScopeUsersToTenant<TUser, TKey>(
        this IServiceCollection services,
        Expression<Func<TUser, TKey>> tenantId,
        Func<IServiceProvider, TenantKey<TKey>> currentTenantId)
        where TUser : class
    {
        services.AddUser(tenantId, services => ToScope(currentTenantId(services)));
        return services;
    }

    /// <summary>
    /// Limits role queries to the current tenant and stamps that id onto roles IdentityNexus creates.
    /// <see cref="TenantKey{TKey}.None"/> leaves the roles unscoped.
    /// </summary>
    /// <typeparam name="TRole">The Identity role type.</typeparam>
    /// <typeparam name="TKey">The type of the tenant id property.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <param name="tenantId">The writable property that stores the tenant id.</param>
    /// <param name="currentTenantId">Reads the tenant for the current request. It is called again for each query and create.</param>
    /// <returns>The same service collection.</returns>
    /// <exception cref="ArgumentException"><paramref name="tenantId"/> is not a writable property.</exception>
    public static IServiceCollection ScopeRolesToTenant<TRole, TKey>(
        this IServiceCollection services,
        Expression<Func<TRole, TKey>> tenantId,
        Func<IServiceProvider, TenantKey<TKey>> currentTenantId)
        where TRole : class
    {
        services.AddRole(tenantId, services => ToScope(currentTenantId(services)));
        return services;
    }

    private static TenantScopeValue<TKey> ToScope<TKey>(TenantKey<TKey> key) =>
        new(key.HasValue, key.Value);
}