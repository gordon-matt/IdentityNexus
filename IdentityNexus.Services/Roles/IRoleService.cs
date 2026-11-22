namespace IdentityNexus.Services.Roles;

/// <summary>
/// Loads and changes roles for the management UI.
/// </summary>
/// <remarks>
/// A duplicate role name becomes a conflict. A missing role becomes not found.
/// Other Identity failures become validation errors. An unexpected exception is logged and returned
/// as an error whose message starts with "Could not".
/// </remarks>
public interface IRoleService
{
    /// <summary>
    /// Lists every role in the current scope, ordered by name, with unmanaged claims.
    /// </summary>
    /// <param name="cancellationToken">Token that cancels the list.</param>
    /// <returns>The roles. A tenant scope limits the list.</returns>
    Task<Result<IReadOnlyList<RoleSummary>>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads one role and its unmanaged claims.
    /// </summary>
    /// <param name="id">The role id.</param>
    /// <param name="cancellationToken">Token that cancels the load.</param>
    /// <returns>The role, or not found when the id is missing or outside the current tenant.</returns>
    Task<Result<RoleSummary>> GetAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a role when <see cref="SaveRoleRequest.Id"/> is blank, and updates it otherwise.
    /// </summary>
    /// <param name="request">The role name and the unmanaged claims to store.</param>
    /// <param name="cancellationToken">Token that cancels the notification that follows the save.</param>
    /// <returns>
    /// The saved role. A blank name is invalid, and a name longer than 256 characters is invalid.
    /// A role that was saved but could not be reloaded is an error.
    /// </returns>
    /// <remarks>
    /// Claim types owned by a host section are left unchanged. A failure part way through may already have saved
    /// the name. Observers are told the role was created or updated unless the role was missing.
    /// A create returns <see cref="ResultStatus.Created"/>; an update returns success.
    /// </remarks>
    Task<Result<RoleSummary>> SaveAsync(SaveRoleRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the role.
    /// </summary>
    /// <param name="id">The role id.</param>
    /// <param name="cancellationToken">Token that cancels the notification that follows a successful delete.</param>
    /// <returns>Success, or not found when the role is missing. Observers are told the role was deleted only after success.</returns>
    Task<Result> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
