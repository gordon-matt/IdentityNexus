namespace IdentityNexus.Services.Models;

/// <summary>Counts shown on the management overview.</summary>
/// <param name="Users">Users in the current tenant scope.</param>
/// <param name="Roles">Roles in the current tenant scope.</param>
/// <param name="LockedOut">Users whose lockout end is still in the future.</param>
/// <param name="UnconfirmedEmail">Users whose email address is not confirmed.</param>
public sealed record IdentityOverview(int Users, int Roles, int LockedOut, int UnconfirmedEmail);

/// <summary>Filters and paging for a user search. Blank text filters are ignored.</summary>
public sealed record UserListQuery
{
    /// <summary>Text matched against the user name, email, and phone number without regard to case.</summary>
    public string? Search { get; init; }

    /// <summary>Role name. Only users in that role are returned. The name is trimmed.</summary>
    public string? Role { get; init; }

    /// <summary>When <see langword="true"/>, only users whose lockout end is still in the future are returned.</summary>
    public bool LockedOutOnly { get; init; }

    /// <summary>When <see langword="true"/>, only users whose email address is not confirmed are returned.</summary>
    public bool UnconfirmedOnly { get; init; }

    /// <summary>One-based page number. The default is 1, and a smaller value is treated as 1.</summary>
    public int Page { get; init; } = 1;

    /// <summary>
    /// Users per page. The default is 25. Zero or less uses <see cref="IdentityNexus.Services.IdentityNexusOptions.PageSize"/>,
    /// and the size that is used is clamped to between 1 and 100.
    /// </summary>
    public int PageSize { get; init; } = 25;
}

/// <summary>One page of a user search.</summary>
/// <param name="Items">The users on this page, ordered by user name and then email.</param>
/// <param name="TotalCount">The number of matches before paging.</param>
/// <param name="Page">The one-based page that was requested.</param>
/// <param name="PageSize">The page size that was used.</param>
public sealed record UserPage(IReadOnlyList<UserSummary> Items, int TotalCount, int Page, int PageSize);

/// <summary>A user row in a search result.</summary>
/// <param name="Id">The user id.</param>
/// <param name="UserName">The user name.</param>
/// <param name="Email">The email address.</param>
/// <param name="EmailConfirmed">Whether the email address has been confirmed.</param>
/// <param name="LockedOut">Whether the lockout end is still in the future.</param>
/// <param name="Roles">Role names, ordered without regard to case.</param>
public sealed record UserSummary(
    string Id,
    string? UserName,
    string? Email,
    bool EmailConfirmed,
    bool LockedOut,
    IReadOnlyList<string> Roles);

/// <summary>A user opened in the editor.</summary>
/// <param name="Id">The user id.</param>
/// <param name="UserName">The user name.</param>
/// <param name="Email">The email address.</param>
/// <param name="EmailConfirmed">Whether the email address has been confirmed.</param>
/// <param name="PhoneNumber">The phone number.</param>
/// <param name="PhoneNumberConfirmed">Whether the phone number has been confirmed.</param>
/// <param name="LockoutEnabled">Whether a failed sign-in can lock the account.</param>
/// <param name="LockoutEnd">When the current lockout ends. <see langword="null"/> when the account is not locked.</param>
/// <param name="TwoFactorEnabled">Whether two-factor authentication is enabled.</param>
/// <param name="AccessFailedCount">Failed sign-in attempts recorded by Identity.</param>
/// <param name="Roles">Role names, ordered without regard to case.</param>
/// <param name="Claims">Claims that are not owned by a host section, ordered by type.</param>
/// <param name="Logins">External logins stored for the user.</param>
public sealed record UserDetail(
    string Id,
    string? UserName,
    string? Email,
    bool EmailConfirmed,
    string? PhoneNumber,
    bool PhoneNumberConfirmed,
    bool LockoutEnabled,
    DateTimeOffset? LockoutEnd,
    bool TwoFactorEnabled,
    int AccessFailedCount,
    IReadOnlyList<string> Roles,
    IReadOnlyList<UserClaim> Claims,
    IReadOnlyList<UserLogin> Logins);

/// <summary>One claim stored on a user or a role.</summary>
/// <param name="Type">The claim type.</param>
/// <param name="Value">The claim value. It is trimmed when the claim is saved.</param>
public sealed record UserClaim(string Type, string Value);

/// <summary>An external login stored on a user.</summary>
/// <param name="LoginProvider">The provider name.</param>
/// <param name="ProviderKey">The provider's key for this user.</param>
/// <param name="ProviderDisplayName">The name shown for the provider, when Identity stored one.</param>
public sealed record UserLogin(string LoginProvider, string ProviderKey, string? ProviderDisplayName);

/// <summary>Values collected to create a user.</summary>
/// <param name="UserName">The user name. It is trimmed, and a blank name is rejected.</param>
/// <param name="Email">The email address. It is trimmed, and a blank address is rejected.</param>
/// <param name="Password">The initial password. A blank password is rejected.</param>
/// <param name="PhoneNumber">The phone number. Blank or <see langword="null"/> leaves it unset.</param>
/// <param name="Roles">Role names to assign. Blank names are dropped and duplicates are ignored without regard to case.</param>
public sealed record CreateUserRequest(
    string UserName,
    string Email,
    string Password,
    string? PhoneNumber,
    IReadOnlyList<string> Roles);

/// <summary>Values written over an existing user.</summary>
/// <param name="Id">The user id. Blank is treated as not found.</param>
/// <param name="UserName">The user name. It is trimmed, and a blank name is rejected.</param>
/// <param name="Email">The email address. It is trimmed, and a blank address is rejected.</param>
/// <param name="EmailConfirmed">Whether the email address has been confirmed.</param>
/// <param name="PhoneNumber">The phone number. Blank or <see langword="null"/> clears it.</param>
/// <param name="PhoneNumberConfirmed">Whether the phone number has been confirmed.</param>
/// <param name="LockoutEnabled">Whether a failed sign-in can lock the account.</param>
/// <param name="LockoutEnd">When the lockout ends. <see langword="null"/> clears the lockout and resets the access-failed count.</param>
/// <param name="TwoFactorEnabled">Whether two-factor authentication is enabled.</param>
/// <param name="Roles">The role names that should remain. Blank names are dropped.</param>
/// <param name="Claims">The unmanaged claims that should remain. Claim types owned by a host section are left as they are.</param>
public sealed record UpdateUserRequest(
    string Id,
    string UserName,
    string Email,
    bool EmailConfirmed,
    string? PhoneNumber,
    bool PhoneNumberConfirmed,
    bool LockoutEnabled,
    DateTimeOffset? LockoutEnd,
    bool TwoFactorEnabled,
    IReadOnlyList<string> Roles,
    IReadOnlyList<UserClaim> Claims);

/// <summary>A replacement password for one user.</summary>
/// <param name="Id">The user id.</param>
/// <param name="Password">The new password. A blank password is rejected. An existing password is removed first.</param>
public sealed record SetPasswordRequest(string Id, string Password);

/// <summary>An external login to remove from one user.</summary>
/// <param name="Id">The user id.</param>
/// <param name="LoginProvider">The provider name.</param>
/// <param name="ProviderKey">The provider's key for this user.</param>
public sealed record RemoveLoginRequest(string Id, string LoginProvider, string ProviderKey);

/// <summary>A role and the claims the generic editor is allowed to show.</summary>
/// <param name="Id">The role id.</param>
/// <param name="Name">The role name.</param>
/// <param name="Claims">Claims that are not owned by a host section, ordered by type and then value.</param>
public sealed record RoleSummary(string Id, string? Name, IReadOnlyList<UserClaim> Claims);

/// <summary>Values used to create or update a role.</summary>
/// <param name="Id">The role id. <see langword="null"/> or blank creates a role.</param>
/// <param name="Name">The role name. It is trimmed. Blank is rejected, and more than 256 characters is rejected.</param>
/// <param name="Claims">The unmanaged claims that should remain. Claim types owned by a host section are left as they are.</param>
public sealed record SaveRoleRequest(string? Id, string Name, IReadOnlyList<UserClaim> Claims);

/// <summary>A well-known claim type offered in the claim editor.</summary>
/// <param name="Name">The short name, such as the <see cref="System.Security.Claims.ClaimTypes"/> field name.</param>
/// <param name="Type">The claim type stored on the user or role.</param>
public sealed record ClaimTypeOption(string Name, string Type);
