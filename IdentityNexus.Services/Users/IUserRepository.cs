namespace IdentityNexus.Services.Users;

/// <summary>
/// Persistence for users. Writes go through the host's user manager so passwords,
/// stamps and lockout stay consistent with the host's Identity configuration.
/// </summary>
/// <remarks>
/// Counts and searches require a queryable user store, such as the Entity Framework Core Identity store,
/// and throw <see cref="InvalidOperationException"/> when the store cannot be queried.
/// A registered tenant rule limits those queries and hides users that belong to another tenant.
/// Creating a user stamps the current tenant id when the rule has one.
/// </remarks>
public interface IUserRepository
{
    /// <summary>
    /// Counts users, accounts whose lockout end is still in the future, and users whose email is not confirmed.
    /// </summary>
    /// <param name="cancellationToken">Token that cancels the count.</param>
    /// <returns>The three counts for the current tenant scope.</returns>
    Task<(int Users, int LockedOut, int UnconfirmedEmail)> CountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns one page of users matching <paramref name="query"/>, ordered by user name and then email.
    /// </summary>
    /// <param name="query">
    /// The filters and page. A blank search or role is ignored. Search matches the user name, email, or phone number
    /// without regard to case. The page is one-based and is not clamped here.
    /// </param>
    /// <param name="cancellationToken">Token that cancels the search.</param>
    /// <returns>The page, including the total number of matches before paging.</returns>
    Task<UserPage> SearchAsync(UserListQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads one user in the current tenant, including roles, unmanaged claims, and external logins.
    /// </summary>
    /// <param name="id">The user id.</param>
    /// <param name="cancellationToken">Token that cancels the load. The lookup itself is not cancelled.</param>
    /// <returns>The user, or <see langword="null"/> when the id is missing or outside the current tenant.</returns>
    Task<UserDetail?> FindAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates the user with <see cref="CreateUserRequest.Password"/>, then sets the phone number and roles.
    /// </summary>
    /// <param name="request">The user name and email are trimmed. Blank role names are dropped.</param>
    /// <param name="cancellationToken">Unused. The Identity managers do not take this token.</param>
    /// <returns>
    /// The new id and a successful result, or a failed result. The id is <see langword="null"/> only when the account itself was not created.
    /// A later phone or role failure still returns the new id.
    /// </returns>
    Task<(string? Id, IdentityResult Result)> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the user's fields in order and stops at the first Identity failure.
    /// </summary>
    /// <param name="request">
    /// The saved values. A blank phone number clears the phone number. A null lockout end also resets the access-failed count.
    /// Claim types owned by a host section are neither removed nor added.
    /// </param>
    /// <param name="cancellationToken">Unused. The Identity managers do not take this token.</param>
    /// <returns>Success, or a failed result. A missing user or a user outside the tenant uses the code <c>UserNotFound</c>.</returns>
    Task<IdentityResult> UpdateAsync(UpdateUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the current password when the user has one, then adds <paramref name="password"/>.
    /// </summary>
    /// <param name="id">The user id.</param>
    /// <param name="password">The new password.</param>
    /// <param name="cancellationToken">Unused. The Identity managers do not take this token.</param>
    /// <returns>Success, or a failed result. A missing user uses the code <c>UserNotFound</c>.</returns>
    Task<IdentityResult> SetPasswordAsync(string id, string password, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the external login identified by <paramref name="loginProvider"/> and <paramref name="providerKey"/>.
    /// </summary>
    /// <param name="id">The user id.</param>
    /// <param name="loginProvider">The login provider name.</param>
    /// <param name="providerKey">The provider's key for this user.</param>
    /// <param name="cancellationToken">Unused. The Identity managers do not take this token.</param>
    /// <returns>Success, or a failed result. A missing user uses the code <c>UserNotFound</c>.</returns>
    Task<IdentityResult> RemoveLoginAsync(string id, string loginProvider, string providerKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Turns two-factor authentication off, then resets the authenticator key.
    /// </summary>
    /// <param name="id">The user id.</param>
    /// <param name="cancellationToken">Unused. The Identity managers do not take this token.</param>
    /// <returns>Success, or a failed result. A missing user uses the code <c>UserNotFound</c>. The key is left unchanged when two-factor cannot be turned off.</returns>
    Task<IdentityResult> ResetAuthenticatorAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the user.
    /// </summary>
    /// <param name="id">The user id.</param>
    /// <param name="cancellationToken">Unused. The Identity managers do not take this token.</param>
    /// <returns>Success, or a failed result. A missing user uses the code <c>UserNotFound</c>.</returns>
    Task<IdentityResult> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
