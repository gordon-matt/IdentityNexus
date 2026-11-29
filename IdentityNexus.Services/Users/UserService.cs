using System.Security.Claims;
using IdentityNexus.Services.Extensibility;
using IdentityNexus.Services.Roles;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace IdentityNexus.Services.Users;

/// <summary>Loads and changes users for the management UI.</summary>
public sealed class UserService(
    ILogger<UserService> logger,
    IOptions<IdentityNexusOptions> options,
    AuthenticationStateProvider authentication,
    IUserRepository users,
    IRoleRepository roles,
    IdentityChangeNotifier changes,
    IStringLocalizer T) : IUserService
{
    private const int MaxPageSize = 100;

    /// <inheritdoc />
    public Task<Result<IdentityOverview>> GetOverviewAsync(CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotLoadOverview, async () =>
        {
            var counts = await users.CountAsync(cancellationToken);
            int roleCount = await roles.CountAsync(cancellationToken);
            return Result<IdentityOverview>.Success(new IdentityOverview(counts.Users, roleCount, counts.LockedOut, counts.UnconfirmedEmail));
        });

    /// <inheritdoc />
    public Task<Result<UserPage>> SearchAsync(UserListQuery query, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotSearchUsers, async () =>
        {
            int pageSize = Math.Clamp(query.PageSize <= 0 ? options.Value.PageSize : query.PageSize, 1, MaxPageSize);
            int page = Math.Max(1, query.Page);

            var pageResult = await users.SearchAsync(query with { Page = page, PageSize = pageSize }, cancellationToken);
            return Result<UserPage>.Success(pageResult);
        });

    /// <inheritdoc />
    public Task<Result<UserDetail>> GetAsync(string id, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotLoadUser, async () =>
        {
            var user = await users.FindAsync(id, cancellationToken);
            return user is null
                ? Result<UserDetail>.NotFound(T[IdentityNexusStrings.Errors.UserNotFound])
                : Result<UserDetail>.Success(user);
        });

    /// <inheritdoc />
    public Task<Result<UserDetail>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotCreateUser, async () =>
        {
            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                return Result<UserDetail>.Invalid(Required("UserName", T[IdentityNexusStrings.Errors.UserNameRequired]));
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return Result<UserDetail>.Invalid(Required("Email", T[IdentityNexusStrings.Errors.EmailRequired]));
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return Result<UserDetail>.Invalid(Required("Password", T[IdentityNexusStrings.Errors.PasswordRequired]));
            }

            var (id, identity) = await users.CreateAsync(request, cancellationToken);
            await changes.NotifyAsync(IdentitySubjectKind.User, id, IdentityChangeType.Created, cancellationToken);
            if (!identity.Succeeded)
            {
                var failed = IdentityResultMapper.ToResult<UserDetail>(identity);
                return id is null
                    ? failed
                    : Result<UserDetail>.Invalid(new ValidationError
                    {
                        Identifier = "Roles",
                        ErrorMessage = T[IdentityNexusStrings.Errors.UserCreatedFollowUpFailed, FirstMessage(failed)],
                    });
            }

            var created = await users.FindAsync(id!, cancellationToken);
            return created is null
                ? Result<UserDetail>.Error(T[IdentityNexusStrings.Errors.UserCreatedNotLoaded])
                : Result<UserDetail>.Created(created);
        });

    /// <inheritdoc />
    public Task<Result<UserDetail>> UpdateAsync(UpdateUserRequest request, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotUpdateUser, async () =>
        {
            if (string.IsNullOrWhiteSpace(request.Id))
            {
                return Result<UserDetail>.NotFound(T[IdentityNexusStrings.Errors.UserNotFound]);
            }

            if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Email))
            {
                return Result<UserDetail>.Invalid(Required("UserName", T[IdentityNexusStrings.Errors.UserNameAndEmailRequired]));
            }

            string? currentId = await CurrentUserIdAsync();
            if (string.Equals(currentId, request.Id, StringComparison.Ordinal)
                && request.LockoutEnd is { } end
                && end > DateTimeOffset.UtcNow)
            {
                return Result<UserDetail>.Conflict(T[IdentityNexusStrings.Errors.CannotLockSelf]);
            }

            var identity = await users.UpdateAsync(request, cancellationToken);
            if (!IsMissing(identity))
            {
                // A failure part way through may already have saved the earlier changes.
                await changes.NotifyAsync(IdentitySubjectKind.User, request.Id, IdentityChangeType.Updated, cancellationToken);
            }

            if (!identity.Succeeded)
            {
                return NotFoundOr(identity);
            }

            var updated = await users.FindAsync(request.Id, cancellationToken);
            return updated is null
                ? Result<UserDetail>.NotFound(T[IdentityNexusStrings.Errors.UserNotFound])
                : Result<UserDetail>.Success(updated);
        });

    /// <inheritdoc />
    public Task<Result> SetPasswordAsync(SetPasswordRequest request, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotSetPassword, async () =>
        {
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return Result.Invalid(Required("Password", T[IdentityNexusStrings.Errors.PasswordRequired]));
            }

            var identity = await users.SetPasswordAsync(request.Id, request.Password, cancellationToken);
            return await UpdatedAsync(request.Id, identity, cancellationToken);
        });

    /// <inheritdoc />
    public Task<Result> RemoveLoginAsync(RemoveLoginRequest request, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotRemoveLogin, async () =>
        {
            var identity = await users.RemoveLoginAsync(request.Id, request.LoginProvider, request.ProviderKey, cancellationToken);
            return await UpdatedAsync(request.Id, identity, cancellationToken);
        });

    /// <inheritdoc />
    public Task<Result> ResetAuthenticatorAsync(string id, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotResetAuthenticator, async () =>
        {
            var identity = await users.ResetAuthenticatorAsync(id, cancellationToken);
            return await UpdatedAsync(id, identity, cancellationToken);
        });

    /// <inheritdoc />
    public Task<Result> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotDeleteUser, async () =>
        {
            string? currentId = await CurrentUserIdAsync();
            if (string.Equals(currentId, id, StringComparison.Ordinal))
            {
                return Result.Conflict(T[IdentityNexusStrings.Errors.CannotDeleteSelf]);
            }

            var identity = await users.DeleteAsync(id, cancellationToken);
            if (identity.Succeeded)
            {
                await changes.NotifyAsync(IdentitySubjectKind.User, id, IdentityChangeType.Deleted, cancellationToken);
                return Result.Success();
            }

            return IsMissing(identity)
                ? Result.NotFound(T[IdentityNexusStrings.Errors.UserNotFound])
                : IdentityResultMapper.ToResult(identity);
        });

    private async Task<string?> CurrentUserIdAsync()
    {
        var state = await authentication.GetAuthenticationStateAsync();
        return state.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private async Task<Result> UpdatedAsync(string id, IdentityResult identity, CancellationToken cancellationToken)
    {
        if (!identity.Succeeded)
        {
            return IdentityResultMapper.ToResult(identity);
        }

        await changes.NotifyAsync(IdentitySubjectKind.User, id, IdentityChangeType.Updated, cancellationToken);
        return Result.Success();
    }

    private static bool IsMissing(IdentityResult identity) =>
        identity.Errors.Any(error => error.Code == "UserNotFound");

    private Result<UserDetail> NotFoundOr(IdentityResult identity) =>
        IsMissing(identity)
            ? Result<UserDetail>.NotFound(T[IdentityNexusStrings.Errors.UserNotFound])
            : IdentityResultMapper.ToResult<UserDetail>(identity);

    private async Task<Result<TResult>> RunAsync<TResult>(string key, Func<Task<Result<TResult>>> work)
    {
        try
        {
            return await work();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "IdentityNexus operation {Operation} failed.", key);
            return Result<TResult>.Error(T[key]);
        }
    }

    private async Task<Result> RunAsync(string key, Func<Task<Result>> work)
    {
        try
        {
            return await work();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "IdentityNexus operation {Operation} failed.", key);
            return Result.Error(T[key]);
        }
    }

    private static ValidationError Required(string field, string message) => new()
    {
        Identifier = field,
        ErrorMessage = message,
    };

    private string FirstMessage(IResult result) =>
        result.GetDisplayMessages().FirstOrDefault() ?? T[IdentityNexusStrings.Errors.CheckUser];
}