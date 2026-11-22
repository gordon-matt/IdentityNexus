namespace IdentityNexus.Services.Roles;

/// <summary>
/// Persistence for roles. Writes go through the host's role manager.
/// </summary>
/// <remarks>
/// Counts and lists require a queryable role store, such as the Entity Framework Core Identity store,
/// and throw <see cref="InvalidOperationException"/> when the store cannot be queried.
/// A registered tenant rule limits those queries and hides roles that belong to another tenant.
/// Creating a role stamps the current tenant id when the rule has one.
/// </remarks>
public interface IRoleRepository
{
    /// <summary>
    /// Counts the roles in the current tenant scope.
    /// </summary>
    /// <param name="cancellationToken">Token that cancels the count.</param>
    /// <returns>The number of roles.</returns>
    Task<int> CountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists every role in the current scope, ordered by name, with unmanaged claims.
    /// </summary>
    /// <param name="cancellationToken">Token that cancels the list.</param>
    /// <returns>The roles. Claim types owned by a host section are omitted.</returns>
    Task<IReadOnlyList<RoleSummary>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads one role in the current tenant and its unmanaged claims.
    /// </summary>
    /// <param name="id">The role id.</param>
    /// <param name="cancellationToken">Token that cancels the load. The lookup itself is not cancelled.</param>
    /// <returns>The role, or <see langword="null"/> when the id is missing or outside the current tenant.</returns>
    Task<RoleSummary?> FindAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a role named <paramref name="name"/> and then stores <paramref name="claims"/>.
    /// </summary>
    /// <param name="name">The role name. It is trimmed.</param>
    /// <param name="claims">The claims to add. Blank types are dropped, and types owned by a host section are ignored.</param>
    /// <param name="cancellationToken">Unused. The Identity managers do not take this token.</param>
    /// <returns>
    /// The new id and a successful result, or a failed result. The id is <see langword="null"/> only when the role itself was not created.
    /// A later claim failure still returns the new id.
    /// </returns>
    Task<(string? Id, IdentityResult Result)> CreateAsync(string name, IReadOnlyList<UserClaim> claims, CancellationToken cancellationToken = default);

    /// <summary>
    /// Renames the role and replaces its unmanaged claims.
    /// </summary>
    /// <param name="id">The role id.</param>
    /// <param name="name">The new name. It is trimmed.</param>
    /// <param name="claims">The claims that should remain. Types owned by a host section are left unchanged.</param>
    /// <param name="cancellationToken">Unused. The Identity managers do not take this token.</param>
    /// <returns>Success, or a failed result. A missing role uses the code <c>RoleNotFound</c>. The method stops at the first failure.</returns>
    Task<IdentityResult> UpdateAsync(string id, string name, IReadOnlyList<UserClaim> claims, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the role.
    /// </summary>
    /// <param name="id">The role id.</param>
    /// <param name="cancellationToken">Unused. The Identity managers do not take this token.</param>
    /// <returns>Success, or a failed result. A missing role uses the code <c>RoleNotFound</c>.</returns>
    Task<IdentityResult> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
