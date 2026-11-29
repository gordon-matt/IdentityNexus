namespace IdentityNexus.Services.Localization;

/// <summary>
/// Catalog keys for the management UI. Each value is a key, not the English text.
/// The invariant text lives in <see cref="LanguagePackInvariant"/>.
/// A host that adds another language uses these same keys.
/// </summary>
public static class IdentityNexusStrings
{
    /// <summary>Key prefix. The value is <c>IdentityNexus/</c>.</summary>
    public const string Prefix = "IdentityNexus/";

    /// <summary>Shared menu and the sidebar.</summary>
    public static class Nav
    {
        /// <summary>Catalog key <c>IdentityNexus/Nav.Identity</c>.</summary>
        public const string Identity = Prefix + "Nav.Identity";

        /// <summary>Catalog key <c>IdentityNexus/Nav.Overview</c>.</summary>
        public const string Overview = Prefix + "Nav.Overview";

        /// <summary>Catalog key <c>IdentityNexus/Nav.Users</c>.</summary>
        public const string Users = Prefix + "Nav.Users";

        /// <summary>Catalog key <c>IdentityNexus/Nav.Roles</c>.</summary>
        public const string Roles = Prefix + "Nav.Roles";
    }

    /// <summary>The document shell, including the boot screen and a missing page.</summary>
    public static class Shell
    {
        /// <summary>Catalog key <c>IdentityNexus/Shell.Loading</c>.</summary>
        public const string Loading = Prefix + "Shell.Loading";

        /// <summary>Catalog key <c>IdentityNexus/Shell.CouldNotLoad</c>.</summary>
        public const string CouldNotLoad = Prefix + "Shell.CouldNotLoad";

        /// <summary>Catalog key <c>IdentityNexus/Shell.BackToSite</c>.</summary>
        public const string BackToSite = Prefix + "Shell.BackToSite";

        /// <summary>Catalog key <c>IdentityNexus/Shell.SignOut</c>.</summary>
        public const string SignOut = Prefix + "Shell.SignOut";

        /// <summary>Catalog key <c>IdentityNexus/Shell.PageMissingTitle</c>.</summary>
        public const string PageMissingTitle = Prefix + "Shell.PageMissingTitle";

        /// <summary>Catalog key <c>IdentityNexus/Shell.PageMissingBody</c>.</summary>
        public const string PageMissingBody = Prefix + "Shell.PageMissingBody";

        /// <summary>Catalog key <c>IdentityNexus/Shell.BackToOverview</c>.</summary>
        public const string BackToOverview = Prefix + "Shell.BackToOverview";
    }

    /// <summary>Words used by more than one editor.</summary>
    public static class Common
    {
        /// <summary>Catalog key <c>IdentityNexus/Common.Close</c>.</summary>
        public const string Close = Prefix + "Common.Close";

        /// <summary>Catalog key <c>IdentityNexus/Common.Cancel</c>.</summary>
        public const string Cancel = Prefix + "Common.Cancel";

        /// <summary>Catalog key <c>IdentityNexus/Common.Create</c>.</summary>
        public const string Create = Prefix + "Common.Create";

        /// <summary>Catalog key <c>IdentityNexus/Common.Save</c>.</summary>
        public const string Save = Prefix + "Common.Save";

        /// <summary>Catalog key <c>IdentityNexus/Common.Delete</c>.</summary>
        public const string Delete = Prefix + "Common.Delete";

        /// <summary>Catalog key <c>IdentityNexus/Common.Name</c>.</summary>
        public const string Name = Prefix + "Common.Name";

        /// <summary>Catalog key <c>IdentityNexus/Common.Claims</c>.</summary>
        public const string Claims = Prefix + "Common.Claims";

        /// <summary>Catalog key <c>IdentityNexus/Common.Type</c>.</summary>
        public const string Type = Prefix + "Common.Type";

        /// <summary>Catalog key <c>IdentityNexus/Common.Value</c>.</summary>
        public const string Value = Prefix + "Common.Value";

        /// <summary>Catalog key <c>IdentityNexus/Common.ChooseType</c>.</summary>
        public const string ChooseType = Prefix + "Common.ChooseType";

        /// <summary>Catalog key <c>IdentityNexus/Common.Custom</c>.</summary>
        public const string Custom = Prefix + "Common.Custom";

        /// <summary>Catalog key <c>IdentityNexus/Common.CustomType</c>.</summary>
        public const string CustomType = Prefix + "Common.CustomType";

        /// <summary>Catalog key <c>IdentityNexus/Common.AddClaim</c>.</summary>
        public const string AddClaim = Prefix + "Common.AddClaim";

        /// <summary>Catalog key <c>IdentityNexus/Common.RemoveClaim</c>.</summary>
        public const string RemoveClaim = Prefix + "Common.RemoveClaim";

        /// <summary>Catalog key <c>IdentityNexus/Common.PreviousPage</c>.</summary>
        public const string PreviousPage = Prefix + "Common.PreviousPage";

        /// <summary>Catalog key <c>IdentityNexus/Common.NextPage</c>.</summary>
        public const string NextPage = Prefix + "Common.NextPage";

        /// <summary>Catalog key <c>IdentityNexus/Common.Page</c>. The text has <c>{0}</c> and <c>{1}</c>.</summary>
        public const string Page = Prefix + "Common.Page";
    }

    /// <summary>The overview page.</summary>
    public static class Overview
    {
        /// <summary>Catalog key <c>IdentityNexus/Overview.Intro</c>.</summary>
        public const string Intro = Prefix + "Overview.Intro";

        /// <summary>Catalog key <c>IdentityNexus/Overview.Loading</c>.</summary>
        public const string Loading = Prefix + "Overview.Loading";

        /// <summary>Catalog key <c>IdentityNexus/Overview.LockedOut</c>.</summary>
        public const string LockedOut = Prefix + "Overview.LockedOut";

        /// <summary>Catalog key <c>IdentityNexus/Overview.EmailUnconfirmed</c>.</summary>
        public const string EmailUnconfirmed = Prefix + "Overview.EmailUnconfirmed";
    }

    /// <summary>The user list.</summary>
    public static class Users
    {
        /// <summary>Catalog key <c>IdentityNexus/Users.AccountCount</c>. The text has <c>{0}</c>.</summary>
        public const string AccountCount = Prefix + "Users.AccountCount";

        /// <summary>Catalog key <c>IdentityNexus/Users.AccountsCount</c>. The text has <c>{0}</c>.</summary>
        public const string AccountsCount = Prefix + "Users.AccountsCount";

        /// <summary>Catalog key <c>IdentityNexus/Users.New</c>.</summary>
        public const string New = Prefix + "Users.New";

        /// <summary>Catalog key <c>IdentityNexus/Users.Search</c>.</summary>
        public const string Search = Prefix + "Users.Search";

        /// <summary>Catalog key <c>IdentityNexus/Users.AllRoles</c>.</summary>
        public const string AllRoles = Prefix + "Users.AllRoles";

        /// <summary>Catalog key <c>IdentityNexus/Users.LockedOut</c>.</summary>
        public const string LockedOut = Prefix + "Users.LockedOut";

        /// <summary>Catalog key <c>IdentityNexus/Users.Unconfirmed</c>.</summary>
        public const string Unconfirmed = Prefix + "Users.Unconfirmed";

        /// <summary>Catalog key <c>IdentityNexus/Users.NoneTitle</c>.</summary>
        public const string NoneTitle = Prefix + "Users.NoneTitle";

        /// <summary>Catalog key <c>IdentityNexus/Users.NoneBody</c>.</summary>
        public const string NoneBody = Prefix + "Users.NoneBody";

        /// <summary>Catalog key <c>IdentityNexus/Users.ColumnUser</c>.</summary>
        public const string ColumnUser = Prefix + "Users.ColumnUser";

        /// <summary>Catalog key <c>IdentityNexus/Users.ColumnRoles</c>.</summary>
        public const string ColumnRoles = Prefix + "Users.ColumnRoles";

        /// <summary>Catalog key <c>IdentityNexus/Users.ColumnStatus</c>.</summary>
        public const string ColumnStatus = Prefix + "Users.ColumnStatus";

        /// <summary>Catalog key <c>IdentityNexus/Users.Locked</c>.</summary>
        public const string Locked = Prefix + "Users.Locked";

        /// <summary>Catalog key <c>IdentityNexus/Users.Active</c>.</summary>
        public const string Active = Prefix + "Users.Active";
    }

    /// <summary>The role list.</summary>
    public static class Roles
    {
        /// <summary>Catalog key <c>IdentityNexus/Roles.RoleCount</c>. The text has <c>{0}</c>.</summary>
        public const string RoleCount = Prefix + "Roles.RoleCount";

        /// <summary>Catalog key <c>IdentityNexus/Roles.RolesCount</c>. The text has <c>{0}</c>.</summary>
        public const string RolesCount = Prefix + "Roles.RolesCount";

        /// <summary>Catalog key <c>IdentityNexus/Roles.New</c>.</summary>
        public const string New = Prefix + "Roles.New";

        /// <summary>Catalog key <c>IdentityNexus/Roles.NoneTitle</c>.</summary>
        public const string NoneTitle = Prefix + "Roles.NoneTitle";

        /// <summary>Catalog key <c>IdentityNexus/Roles.NoneBody</c>.</summary>
        public const string NoneBody = Prefix + "Roles.NoneBody";

        /// <summary>Catalog key <c>IdentityNexus/Roles.ColumnRole</c>.</summary>
        public const string ColumnRole = Prefix + "Roles.ColumnRole";

        /// <summary>Catalog key <c>IdentityNexus/Roles.ColumnClaims</c>.</summary>
        public const string ColumnClaims = Prefix + "Roles.ColumnClaims";
    }

    /// <summary>The user editor.</summary>
    public static class User
    {
        /// <summary>Catalog key <c>IdentityNexus/User.New</c>.</summary>
        public const string New = Prefix + "User.New";

        /// <summary>Catalog key <c>IdentityNexus/User.Untitled</c>.</summary>
        public const string Untitled = Prefix + "User.Untitled";

        /// <summary>Catalog key <c>IdentityNexus/User.Profile</c>.</summary>
        public const string Profile = Prefix + "User.Profile";

        /// <summary>Catalog key <c>IdentityNexus/User.Access</c>.</summary>
        public const string Access = Prefix + "User.Access";

        /// <summary>Catalog key <c>IdentityNexus/User.Security</c>.</summary>
        public const string Security = Prefix + "User.Security";

        /// <summary>Catalog key <c>IdentityNexus/User.UserName</c>.</summary>
        public const string UserName = Prefix + "User.UserName";

        /// <summary>Catalog key <c>IdentityNexus/User.Email</c>.</summary>
        public const string Email = Prefix + "User.Email";

        /// <summary>Catalog key <c>IdentityNexus/User.EmailConfirmed</c>.</summary>
        public const string EmailConfirmed = Prefix + "User.EmailConfirmed";

        /// <summary>Catalog key <c>IdentityNexus/User.Phone</c>.</summary>
        public const string Phone = Prefix + "User.Phone";

        /// <summary>Catalog key <c>IdentityNexus/User.PhoneConfirmed</c>.</summary>
        public const string PhoneConfirmed = Prefix + "User.PhoneConfirmed";

        /// <summary>Catalog key <c>IdentityNexus/User.Password</c>.</summary>
        public const string Password = Prefix + "User.Password";

        /// <summary>Catalog key <c>IdentityNexus/User.ConfirmPassword</c>.</summary>
        public const string ConfirmPassword = Prefix + "User.ConfirmPassword";

        /// <summary>Catalog key <c>IdentityNexus/User.NoRoles</c>.</summary>
        public const string NoRoles = Prefix + "User.NoRoles";

        /// <summary>Catalog key <c>IdentityNexus/User.LockoutEnabled</c>.</summary>
        public const string LockoutEnabled = Prefix + "User.LockoutEnabled";

        /// <summary>Catalog key <c>IdentityNexus/User.LockedOutNow</c>.</summary>
        public const string LockedOutNow = Prefix + "User.LockedOutNow";

        /// <summary>Catalog key <c>IdentityNexus/User.UntilUtc</c>.</summary>
        public const string UntilUtc = Prefix + "User.UntilUtc";

        /// <summary>Catalog key <c>IdentityNexus/User.LockoutBlank</c>.</summary>
        public const string LockoutBlank = Prefix + "User.LockoutBlank";

        /// <summary>Catalog key <c>IdentityNexus/User.TwoFactor</c>.</summary>
        public const string TwoFactor = Prefix + "User.TwoFactor";

        /// <summary>Catalog key <c>IdentityNexus/User.FailedAttempt</c>. The text has <c>{0}</c>.</summary>
        public const string FailedAttempt = Prefix + "User.FailedAttempt";

        /// <summary>Catalog key <c>IdentityNexus/User.FailedAttempts</c>. The text has <c>{0}</c>.</summary>
        public const string FailedAttempts = Prefix + "User.FailedAttempts";

        /// <summary>Catalog key <c>IdentityNexus/User.NoClaims</c>.</summary>
        public const string NoClaims = Prefix + "User.NoClaims";

        /// <summary>Catalog key <c>IdentityNexus/User.NewPassword</c>.</summary>
        public const string NewPassword = Prefix + "User.NewPassword";

        /// <summary>Catalog key <c>IdentityNexus/User.SetPassword</c>.</summary>
        public const string SetPassword = Prefix + "User.SetPassword";

        /// <summary>Catalog key <c>IdentityNexus/User.ExternalLogins</c>.</summary>
        public const string ExternalLogins = Prefix + "User.ExternalLogins";

        /// <summary>Catalog key <c>IdentityNexus/User.NoLogins</c>.</summary>
        public const string NoLogins = Prefix + "User.NoLogins";

        /// <summary>Catalog key <c>IdentityNexus/User.RemoveLogin</c>.</summary>
        public const string RemoveLogin = Prefix + "User.RemoveLogin";

        /// <summary>Catalog key <c>IdentityNexus/User.ResetAuthenticator</c>.</summary>
        public const string ResetAuthenticator = Prefix + "User.ResetAuthenticator";

        /// <summary>Catalog key <c>IdentityNexus/User.Delete</c>.</summary>
        public const string Delete = Prefix + "User.Delete";

        /// <summary>Catalog key <c>IdentityNexus/User.ClaimRequired</c>.</summary>
        public const string ClaimRequired = Prefix + "User.ClaimRequired";

        /// <summary>Catalog key <c>IdentityNexus/User.ClaimDuplicate</c>.</summary>
        public const string ClaimDuplicate = Prefix + "User.ClaimDuplicate";

        /// <summary>Catalog key <c>IdentityNexus/User.PasswordMismatch</c>.</summary>
        public const string PasswordMismatch = Prefix + "User.PasswordMismatch";

        /// <summary>Catalog key <c>IdentityNexus/User.PasswordUpdated</c>.</summary>
        public const string PasswordUpdated = Prefix + "User.PasswordUpdated";

        /// <summary>Catalog key <c>IdentityNexus/User.RemoveLoginTitle</c>.</summary>
        public const string RemoveLoginTitle = Prefix + "User.RemoveLoginTitle";

        /// <summary>Catalog key <c>IdentityNexus/User.RemoveLoginBody</c>. The text has <c>{0}</c>.</summary>
        public const string RemoveLoginBody = Prefix + "User.RemoveLoginBody";

        /// <summary>Catalog key <c>IdentityNexus/User.Remove</c>.</summary>
        public const string Remove = Prefix + "User.Remove";

        /// <summary>Catalog key <c>IdentityNexus/User.ResetAuthenticatorTitle</c>.</summary>
        public const string ResetAuthenticatorTitle = Prefix + "User.ResetAuthenticatorTitle";

        /// <summary>Catalog key <c>IdentityNexus/User.ResetAuthenticatorBody</c>.</summary>
        public const string ResetAuthenticatorBody = Prefix + "User.ResetAuthenticatorBody";

        /// <summary>Catalog key <c>IdentityNexus/User.Reset</c>.</summary>
        public const string Reset = Prefix + "User.Reset";

        /// <summary>Catalog key <c>IdentityNexus/User.AuthenticatorReset</c>.</summary>
        public const string AuthenticatorReset = Prefix + "User.AuthenticatorReset";

        /// <summary>Catalog key <c>IdentityNexus/User.DeleteTitle</c>.</summary>
        public const string DeleteTitle = Prefix + "User.DeleteTitle";

        /// <summary>Catalog key <c>IdentityNexus/User.DeleteBody</c>. The text has <c>{0}</c>.</summary>
        public const string DeleteBody = Prefix + "User.DeleteBody";
    }

    /// <summary>The role editor.</summary>
    public static class Role
    {
        /// <summary>Catalog key <c>IdentityNexus/Role.New</c>.</summary>
        public const string New = Prefix + "Role.New";

        /// <summary>Catalog key <c>IdentityNexus/Role.Details</c>.</summary>
        public const string Details = Prefix + "Role.Details";

        /// <summary>Catalog key <c>IdentityNexus/Role.NoClaims</c>.</summary>
        public const string NoClaims = Prefix + "Role.NoClaims";

        /// <summary>Catalog key <c>IdentityNexus/Role.ClaimRequired</c>.</summary>
        public const string ClaimRequired = Prefix + "Role.ClaimRequired";

        /// <summary>Catalog key <c>IdentityNexus/Role.ClaimDuplicate</c>.</summary>
        public const string ClaimDuplicate = Prefix + "Role.ClaimDuplicate";

        /// <summary>Catalog key <c>IdentityNexus/Role.DeleteTitle</c>.</summary>
        public const string DeleteTitle = Prefix + "Role.DeleteTitle";

        /// <summary>Catalog key <c>IdentityNexus/Role.DeleteBody</c>. The text has <c>{0}</c>.</summary>
        public const string DeleteBody = Prefix + "Role.DeleteBody";
    }

    /// <summary>Messages from saving a user or role, and the sentences used when a result has none of its own.</summary>
    public static class Errors
    {
        /// <summary>Catalog key <c>IdentityNexus/Errors.UserNotFound</c>.</summary>
        public const string UserNotFound = Prefix + "Errors.UserNotFound";

        /// <summary>Catalog key <c>IdentityNexus/Errors.UserNameRequired</c>.</summary>
        public const string UserNameRequired = Prefix + "Errors.UserNameRequired";

        /// <summary>Catalog key <c>IdentityNexus/Errors.EmailRequired</c>.</summary>
        public const string EmailRequired = Prefix + "Errors.EmailRequired";

        /// <summary>Catalog key <c>IdentityNexus/Errors.PasswordRequired</c>.</summary>
        public const string PasswordRequired = Prefix + "Errors.PasswordRequired";

        /// <summary>Catalog key <c>IdentityNexus/Errors.UserNameAndEmailRequired</c>.</summary>
        public const string UserNameAndEmailRequired = Prefix + "Errors.UserNameAndEmailRequired";

        /// <summary>Catalog key <c>IdentityNexus/Errors.UserCreatedFollowUpFailed</c>. The text has <c>{0}</c>.</summary>
        public const string UserCreatedFollowUpFailed = Prefix + "Errors.UserCreatedFollowUpFailed";

        /// <summary>Catalog key <c>IdentityNexus/Errors.UserCreatedNotLoaded</c>.</summary>
        public const string UserCreatedNotLoaded = Prefix + "Errors.UserCreatedNotLoaded";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CannotLockSelf</c>.</summary>
        public const string CannotLockSelf = Prefix + "Errors.CannotLockSelf";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CannotDeleteSelf</c>.</summary>
        public const string CannotDeleteSelf = Prefix + "Errors.CannotDeleteSelf";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CheckUser</c>.</summary>
        public const string CheckUser = Prefix + "Errors.CheckUser";

        /// <summary>Catalog key <c>IdentityNexus/Errors.RolesMissing</c>.</summary>
        public const string RolesMissing = Prefix + "Errors.RolesMissing";

        /// <summary>Catalog key <c>IdentityNexus/Errors.RoleNotFound</c>.</summary>
        public const string RoleNotFound = Prefix + "Errors.RoleNotFound";

        /// <summary>Catalog key <c>IdentityNexus/Errors.RoleNameRequired</c>.</summary>
        public const string RoleNameRequired = Prefix + "Errors.RoleNameRequired";

        /// <summary>Catalog key <c>IdentityNexus/Errors.RoleNameTooLong</c>.</summary>
        public const string RoleNameTooLong = Prefix + "Errors.RoleNameTooLong";

        /// <summary>Catalog key <c>IdentityNexus/Errors.RoleSavedNotLoaded</c>.</summary>
        public const string RoleSavedNotLoaded = Prefix + "Errors.RoleSavedNotLoaded";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotLoadOverview</c>.</summary>
        public const string CouldNotLoadOverview = Prefix + "Errors.CouldNotLoadOverview";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotSearchUsers</c>.</summary>
        public const string CouldNotSearchUsers = Prefix + "Errors.CouldNotSearchUsers";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotLoadUser</c>.</summary>
        public const string CouldNotLoadUser = Prefix + "Errors.CouldNotLoadUser";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotCreateUser</c>.</summary>
        public const string CouldNotCreateUser = Prefix + "Errors.CouldNotCreateUser";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotUpdateUser</c>.</summary>
        public const string CouldNotUpdateUser = Prefix + "Errors.CouldNotUpdateUser";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotSetPassword</c>.</summary>
        public const string CouldNotSetPassword = Prefix + "Errors.CouldNotSetPassword";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotRemoveLogin</c>.</summary>
        public const string CouldNotRemoveLogin = Prefix + "Errors.CouldNotRemoveLogin";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotResetAuthenticator</c>.</summary>
        public const string CouldNotResetAuthenticator = Prefix + "Errors.CouldNotResetAuthenticator";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotDeleteUser</c>.</summary>
        public const string CouldNotDeleteUser = Prefix + "Errors.CouldNotDeleteUser";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotListRoles</c>.</summary>
        public const string CouldNotListRoles = Prefix + "Errors.CouldNotListRoles";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotLoadRole</c>.</summary>
        public const string CouldNotLoadRole = Prefix + "Errors.CouldNotLoadRole";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotSaveRole</c>.</summary>
        public const string CouldNotSaveRole = Prefix + "Errors.CouldNotSaveRole";

        /// <summary>Catalog key <c>IdentityNexus/Errors.CouldNotDeleteRole</c>.</summary>
        public const string CouldNotDeleteRole = Prefix + "Errors.CouldNotDeleteRole";

        /// <summary>Catalog key <c>IdentityNexus/Errors.SectionSaveFailed</c>. The text has <c>{0}</c>.</summary>
        public const string SectionSaveFailed = Prefix + "Errors.SectionSaveFailed";

        /// <summary>Catalog key <c>IdentityNexus/Errors.RecordNotFound</c>.</summary>
        public const string RecordNotFound = Prefix + "Errors.RecordNotFound";

        /// <summary>Catalog key <c>IdentityNexus/Errors.Forbidden</c>.</summary>
        public const string Forbidden = Prefix + "Errors.Forbidden";

        /// <summary>Catalog key <c>IdentityNexus/Errors.Conflict</c>.</summary>
        public const string Conflict = Prefix + "Errors.Conflict";

        /// <summary>Catalog key <c>IdentityNexus/Errors.Invalid</c>.</summary>
        public const string Invalid = Prefix + "Errors.Invalid";

        /// <summary>Catalog key <c>IdentityNexus/Errors.Generic</c>.</summary>
        public const string Generic = Prefix + "Errors.Generic";
    }
}