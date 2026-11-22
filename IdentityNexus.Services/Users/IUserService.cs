namespace IdentityNexus.Services.Users;

/// <summary>
/// Loads and changes users for the management UI.
/// </summary>
/// <remarks>
/// A duplicate user name or email becomes a conflict. A missing user becomes not found.
/// Other Identity failures become validation errors. An unexpected exception is logged and returned
/// as an error whose message starts with "Could not".
/// </remarks>
public interface IUserService
{
    /// <summary>
    /// Counts users, roles, accounts locked out now, and users whose email is not confirmed.
    /// </summary>
    /// <param name="cancellationToken">Token that cancels the count.</param>
    /// <returns>The four counts. A tenant scope limits the user counts; roles are counted in their own scope.</returns>
    Task<Result<IdentityOverview>> GetOverviewAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns one page of users matching <paramref name="query"/>.
    /// </summary>
    /// <param name="query">The search text, role, lockout and confirmation filters, and page.</param>
    /// <param name="cancellationToken">Token that cancels the search.</param>
    /// <returns>The matching page. The page number is at least 1, and the page size is clamped to between 1 and 100.</returns>
    /// <remarks>
    /// A page size of zero or less uses <see cref="IdentityNexusOptions.PageSize"/>.
    /// Search matches the user name, email, or phone number without regard to case.
    /// </remarks>
    Task<Result<UserPage>> SearchAsync(UserListQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads one user, including roles, unmanaged claims, and external logins.
    /// </summary>
    /// <param name="id">The user id.</param>
    /// <param name="cancellationToken">Token that cancels the load.</param>
    /// <returns>The user, or not found when the id is missing or outside the current tenant.</returns>
    Task<Result<UserDetail>> GetAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a user, then sets the phone number and roles when they were supplied.
    /// </summary>
    /// <param name="request">The user name, email, password, optional phone number, and roles.</param>
    /// <param name="cancellationToken">Token that cancels the notification that follows the create.</param>
    /// <returns>
    /// The created user. A blank user name, email, or password is invalid.
    /// A user that was created but whose phone number or roles could not be saved is also invalid, and the account is left in place.
    /// </returns>
    /// <remarks>
    /// Observers are told the user was created once the account exists, including when a later phone or role change failed.
    /// </remarks>
    Task<Result<UserDetail>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the user's name, email, phone, confirmation flags, lockout, two-factor setting, roles, and unmanaged claims.
    /// </summary>
    /// <param name="request">The saved field values. Claim types owned by a host section are left unchanged.</param>
    /// <param name="cancellationToken">Token that cancels the notification that follows the update.</param>
    /// <returns>
    /// The reloaded user. A blank id is not found. A blank user name or email is invalid.
    /// Locking the signed-in account is a conflict.
    /// </returns>
    /// <remarks>
    /// A failure part way through may already have saved the earlier fields. Observers are still told the user was updated,
    /// unless the user was missing. Clearing the lockout end also resets the access-failed count.
    /// </remarks>
    Task<Result<UserDetail>> UpdateAsync(UpdateUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the user's password. An existing password is removed first.
    /// </summary>
    /// <param name="request">The user id and the new password.</param>
    /// <param name="cancellationToken">Token that cancels the notification that follows a successful change.</param>
    /// <returns>Success, or invalid when the password is blank. Observers are told the user was updated only after success.</returns>
    Task<Result> SetPasswordAsync(SetPasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes one external login from the user.
    /// </summary>
    /// <param name="request">The user id, login provider, and provider key.</param>
    /// <param name="cancellationToken">Token that cancels the notification that follows a successful removal.</param>
    /// <returns>Success, or not found when the user is missing. Observers are told the user was updated only after success.</returns>
    Task<Result> RemoveLoginAsync(RemoveLoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Turns two-factor authentication off and resets the authenticator key.
    /// </summary>
    /// <param name="id">The user id.</param>
    /// <param name="cancellationToken">Token that cancels the notification that follows a successful reset.</param>
    /// <returns>Success, or not found when the user is missing. Observers are told the user was updated only after success.</returns>
    Task<Result> ResetAuthenticatorAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the user.
    /// </summary>
    /// <param name="id">The user id.</param>
    /// <param name="cancellationToken">Token that cancels the notification that follows a successful delete.</param>
    /// <returns>
    /// Success, not found when the user is missing, or a conflict when <paramref name="id"/> is the signed-in user.
    /// The signed-in user is the name identifier on the current principal.
    /// </returns>
    Task<Result> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
