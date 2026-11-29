namespace IdentityNexus.Services.Localization;

/// <summary>
/// English text shipped with IdentityNexus. The culture is invariant, so it is the fallback
/// when a host has no translation. Another assembly can ship a pack for a specific culture
/// and use <see cref="IdentityNexusStrings"/> for the keys.
/// </summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <summary>The invariant strings.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build()
    {
        var text = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [IdentityNexusStrings.Nav.Identity] = "Identity",
            [IdentityNexusStrings.Nav.Overview] = "Overview",
            [IdentityNexusStrings.Nav.Users] = "Users",
            [IdentityNexusStrings.Nav.Roles] = "Roles",

            [IdentityNexusStrings.Shell.Loading] = "Loading",
            [IdentityNexusStrings.Shell.CouldNotLoad] = "The management UI could not be loaded. Check that the host serves static web assets.",
            [IdentityNexusStrings.Shell.BackToSite] = "Back to the site",
            [IdentityNexusStrings.Shell.SignOut] = "Sign out",
            [IdentityNexusStrings.Shell.PageMissingTitle] = "That page isn't here",
            [IdentityNexusStrings.Shell.PageMissingBody] = "The link doesn't match a page in IdentityNexus.",
            [IdentityNexusStrings.Shell.BackToOverview] = "Back to the overview",

            [IdentityNexusStrings.Common.Close] = "Close",
            [IdentityNexusStrings.Common.Cancel] = "Cancel",
            [IdentityNexusStrings.Common.Create] = "Create",
            [IdentityNexusStrings.Common.Save] = "Save",
            [IdentityNexusStrings.Common.Delete] = "Delete",
            [IdentityNexusStrings.Common.Name] = "Name",
            [IdentityNexusStrings.Common.Claims] = "Claims",
            [IdentityNexusStrings.Common.Type] = "Type",
            [IdentityNexusStrings.Common.Value] = "Value",
            [IdentityNexusStrings.Common.ChooseType] = "Choose a type",
            [IdentityNexusStrings.Common.Custom] = "Custom",
            [IdentityNexusStrings.Common.CustomType] = "Custom type",
            [IdentityNexusStrings.Common.AddClaim] = "Add claim",
            [IdentityNexusStrings.Common.RemoveClaim] = "Remove claim",
            [IdentityNexusStrings.Common.PreviousPage] = "Previous page",
            [IdentityNexusStrings.Common.NextPage] = "Next page",
            [IdentityNexusStrings.Common.Page] = "Page {0} of {1}",

            [IdentityNexusStrings.Overview.Intro] = "Accounts and roles in this application's Identity store.",
            [IdentityNexusStrings.Overview.Loading] = "Loading…",
            [IdentityNexusStrings.Overview.LockedOut] = "Locked out",
            [IdentityNexusStrings.Overview.EmailUnconfirmed] = "Email unconfirmed",

            [IdentityNexusStrings.Users.AccountCount] = "{0} account",
            [IdentityNexusStrings.Users.AccountsCount] = "{0} accounts",
            [IdentityNexusStrings.Users.New] = "New user",
            [IdentityNexusStrings.Users.Search] = "Search name, email or phone",
            [IdentityNexusStrings.Users.AllRoles] = "All roles",
            [IdentityNexusStrings.Users.LockedOut] = "Locked out",
            [IdentityNexusStrings.Users.Unconfirmed] = "Unconfirmed",
            [IdentityNexusStrings.Users.NoneTitle] = "No users match",
            [IdentityNexusStrings.Users.NoneBody] = "Try a different search, or create the first account.",
            [IdentityNexusStrings.Users.ColumnUser] = "User",
            [IdentityNexusStrings.Users.ColumnRoles] = "Roles",
            [IdentityNexusStrings.Users.ColumnStatus] = "Status",
            [IdentityNexusStrings.Users.Locked] = "Locked",
            [IdentityNexusStrings.Users.Active] = "Active",

            [IdentityNexusStrings.Roles.RoleCount] = "{0} role",
            [IdentityNexusStrings.Roles.RolesCount] = "{0} roles",
            [IdentityNexusStrings.Roles.New] = "New role",
            [IdentityNexusStrings.Roles.NoneTitle] = "No roles yet",
            [IdentityNexusStrings.Roles.NoneBody] = "Create one, then assign it from a user's Access tab.",
            [IdentityNexusStrings.Roles.ColumnRole] = "Role",
            [IdentityNexusStrings.Roles.ColumnClaims] = "Claims",

            [IdentityNexusStrings.User.New] = "New user",
            [IdentityNexusStrings.User.Untitled] = "User",
            [IdentityNexusStrings.User.Profile] = "Profile",
            [IdentityNexusStrings.User.Access] = "Access",
            [IdentityNexusStrings.User.Security] = "Security",
            [IdentityNexusStrings.User.UserName] = "User name",
            [IdentityNexusStrings.User.Email] = "Email",
            [IdentityNexusStrings.User.EmailConfirmed] = "Email confirmed",
            [IdentityNexusStrings.User.Phone] = "Phone",
            [IdentityNexusStrings.User.PhoneConfirmed] = "Phone confirmed",
            [IdentityNexusStrings.User.Password] = "Password",
            [IdentityNexusStrings.User.ConfirmPassword] = "Confirm password",
            [IdentityNexusStrings.User.NoRoles] = "No roles yet. Create one from the Roles page, then come back.",
            [IdentityNexusStrings.User.LockoutEnabled] = "Lockout enabled",
            [IdentityNexusStrings.User.LockedOutNow] = "Locked out now",
            [IdentityNexusStrings.User.UntilUtc] = "Until (UTC)",
            [IdentityNexusStrings.User.LockoutBlank] = "Leave the time blank to keep the account locked.",
            [IdentityNexusStrings.User.TwoFactor] = "Two-factor authentication",
            [IdentityNexusStrings.User.FailedAttempt] = "{0} failed sign-in attempt. Clearing the lockout resets the count.",
            [IdentityNexusStrings.User.FailedAttempts] = "{0} failed sign-in attempts. Clearing the lockout resets the count.",
            [IdentityNexusStrings.User.NoClaims] = "No claims on this account.",
            [IdentityNexusStrings.User.NewPassword] = "New password",
            [IdentityNexusStrings.User.SetPassword] = "Set password",
            [IdentityNexusStrings.User.ExternalLogins] = "External logins",
            [IdentityNexusStrings.User.NoLogins] = "None linked.",
            [IdentityNexusStrings.User.RemoveLogin] = "Remove login",
            [IdentityNexusStrings.User.ResetAuthenticator] = "Reset authenticator",
            [IdentityNexusStrings.User.Delete] = "Delete user",
            [IdentityNexusStrings.User.ClaimRequired] = "Enter a claim type and a value.",
            [IdentityNexusStrings.User.ClaimDuplicate] = "That claim is already on the account.",
            [IdentityNexusStrings.User.PasswordMismatch] = "The passwords do not match.",
            [IdentityNexusStrings.User.PasswordUpdated] = "Password updated.",
            [IdentityNexusStrings.User.RemoveLoginTitle] = "Remove login",
            [IdentityNexusStrings.User.RemoveLoginBody] = "Remove the {0} login from this account?",
            [IdentityNexusStrings.User.Remove] = "Remove",
            [IdentityNexusStrings.User.ResetAuthenticatorTitle] = "Reset authenticator",
            [IdentityNexusStrings.User.ResetAuthenticatorBody] = "This turns off two-factor authentication and clears the authenticator key.",
            [IdentityNexusStrings.User.Reset] = "Reset",
            [IdentityNexusStrings.User.AuthenticatorReset] = "Authenticator reset.",
            [IdentityNexusStrings.User.DeleteTitle] = "Delete user",
            [IdentityNexusStrings.User.DeleteBody] = "Delete {0}? This cannot be undone.",

            [IdentityNexusStrings.Role.New] = "New role",
            [IdentityNexusStrings.Role.Details] = "Details",
            [IdentityNexusStrings.Role.NoClaims] = "No claims on this role.",
            [IdentityNexusStrings.Role.ClaimRequired] = "Enter a claim type and a value.",
            [IdentityNexusStrings.Role.ClaimDuplicate] = "That claim is already on the role.",
            [IdentityNexusStrings.Role.DeleteTitle] = "Delete role",
            [IdentityNexusStrings.Role.DeleteBody] = "Delete {0}? Users keep their accounts, but they lose this role.",

            [IdentityNexusStrings.Errors.UserNotFound] = "That user no longer exists.",
            [IdentityNexusStrings.Errors.UserNameRequired] = "A user name is required.",
            [IdentityNexusStrings.Errors.EmailRequired] = "An email address is required.",
            [IdentityNexusStrings.Errors.PasswordRequired] = "A password is required.",
            [IdentityNexusStrings.Errors.UserNameAndEmailRequired] = "A user name and email address are required.",
            [IdentityNexusStrings.Errors.UserCreatedFollowUpFailed] = "The user was created, but a follow-up change failed. {0}",
            [IdentityNexusStrings.Errors.UserCreatedNotLoaded] = "The user was created but could not be loaded.",
            [IdentityNexusStrings.Errors.CannotLockSelf] = "You cannot lock the account you are signed in with.",
            [IdentityNexusStrings.Errors.CannotDeleteSelf] = "You cannot delete the account you are signed in with.",
            [IdentityNexusStrings.Errors.CheckUser] = "Check the user and try again.",
            [IdentityNexusStrings.Errors.RolesMissing] = "One or more roles do not exist.",
            [IdentityNexusStrings.Errors.RoleNotFound] = "That role no longer exists.",
            [IdentityNexusStrings.Errors.RoleNameRequired] = "A role name is required.",
            [IdentityNexusStrings.Errors.RoleNameTooLong] = "Role names are limited to 256 characters.",
            [IdentityNexusStrings.Errors.RoleSavedNotLoaded] = "The role was saved but could not be loaded.",
            [IdentityNexusStrings.Errors.CouldNotLoadOverview] = "Could not load the overview.",
            [IdentityNexusStrings.Errors.CouldNotSearchUsers] = "Could not search users.",
            [IdentityNexusStrings.Errors.CouldNotLoadUser] = "Could not load the user.",
            [IdentityNexusStrings.Errors.CouldNotCreateUser] = "Could not create the user.",
            [IdentityNexusStrings.Errors.CouldNotUpdateUser] = "Could not update the user.",
            [IdentityNexusStrings.Errors.CouldNotSetPassword] = "Could not set the password.",
            [IdentityNexusStrings.Errors.CouldNotRemoveLogin] = "Could not remove the external login.",
            [IdentityNexusStrings.Errors.CouldNotResetAuthenticator] = "Could not reset the authenticator.",
            [IdentityNexusStrings.Errors.CouldNotDeleteUser] = "Could not delete the user.",
            [IdentityNexusStrings.Errors.CouldNotListRoles] = "Could not list roles.",
            [IdentityNexusStrings.Errors.CouldNotLoadRole] = "Could not load the role.",
            [IdentityNexusStrings.Errors.CouldNotSaveRole] = "Could not save the role.",
            [IdentityNexusStrings.Errors.CouldNotDeleteRole] = "Could not delete the role.",
            [IdentityNexusStrings.Errors.SectionSaveFailed] = "{0}: could not be saved.",
            [IdentityNexusStrings.Errors.RecordNotFound] = "That record no longer exists.",
            [IdentityNexusStrings.Errors.Forbidden] = "You are not allowed to do that.",
            [IdentityNexusStrings.Errors.Conflict] = "That conflicts with something that already exists.",
            [IdentityNexusStrings.Errors.Invalid] = "Some of the values supplied were not valid.",
            [IdentityNexusStrings.Errors.Generic] = "Something went wrong. Please try again.",
        };

        return text;
    }
}