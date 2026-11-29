using IdentityNexus.Services.Extensibility;
using Microsoft.Extensions.Localization;

namespace IdentityNexus.Services.Roles;

/// <summary>Loads and changes roles for the management UI.</summary>
public sealed class RoleService(
    ILogger<RoleService> logger,
    IRoleRepository roles,
    IdentityChangeNotifier changes,
    IStringLocalizer T) : IRoleService
{
    /// <inheritdoc />
    public Task<Result<IReadOnlyList<RoleSummary>>> ListAsync(CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotListRoles, async () =>
            Result<IReadOnlyList<RoleSummary>>.Success(await roles.ListAsync(cancellationToken)));

    /// <inheritdoc />
    public Task<Result<RoleSummary>> GetAsync(string id, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotLoadRole, async () =>
        {
            var role = await roles.FindAsync(id, cancellationToken);
            return role is null
                ? Result<RoleSummary>.NotFound(T[IdentityNexusStrings.Errors.RoleNotFound])
                : Result<RoleSummary>.Success(role);
        });

    /// <inheritdoc />
    public Task<Result<RoleSummary>> SaveAsync(SaveRoleRequest request, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotSaveRole, async () =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result<RoleSummary>.Invalid(new ValidationError
                {
                    Identifier = "Name",
                    ErrorMessage = T[IdentityNexusStrings.Errors.RoleNameRequired],
                });
            }

            if (request.Name.Trim().Length > 256)
            {
                return Result<RoleSummary>.Invalid(new ValidationError
                {
                    Identifier = "Name",
                    ErrorMessage = T[IdentityNexusStrings.Errors.RoleNameTooLong],
                });
            }

            string? id = request.Id;
            IdentityResult identity;
            bool isNew = string.IsNullOrWhiteSpace(id);

            if (isNew)
            {
                var created = await roles.CreateAsync(request.Name, request.Claims, cancellationToken);
                id = created.Id;
                identity = created.Result;
            }
            else
            {
                identity = await roles.UpdateAsync(id!, request.Name, request.Claims, cancellationToken);
            }

            if (!IsMissing(identity))
            {
                // A failure part way through may already have saved the earlier changes.
                await changes.NotifyAsync(IdentitySubjectKind.Role, id, isNew ? IdentityChangeType.Created : IdentityChangeType.Updated, cancellationToken);
            }

            if (!identity.Succeeded)
            {
                return IsMissing(identity)
                    ? Result<RoleSummary>.NotFound(T[IdentityNexusStrings.Errors.RoleNotFound])
                    : IdentityResultMapper.ToResult<RoleSummary>(identity);
            }

            var saved = await roles.FindAsync(id!, cancellationToken);
            return saved is null
                ? Result<RoleSummary>.Error(T[IdentityNexusStrings.Errors.RoleSavedNotLoaded])
                : string.IsNullOrWhiteSpace(request.Id)
                    ? Result<RoleSummary>.Created(saved)
                    : Result<RoleSummary>.Success(saved);
        });

    /// <inheritdoc />
    public Task<Result> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        RunAsync(IdentityNexusStrings.Errors.CouldNotDeleteRole, async () =>
        {
            var identity = await roles.DeleteAsync(id, cancellationToken);
            if (identity.Succeeded)
            {
                await changes.NotifyAsync(IdentitySubjectKind.Role, id, IdentityChangeType.Deleted, cancellationToken);
                return Result.Success();
            }

            return IsMissing(identity)
                ? Result.NotFound(T[IdentityNexusStrings.Errors.RoleNotFound])
                : IdentityResultMapper.ToResult(identity);
        });

    private static bool IsMissing(IdentityResult identity) =>
        identity.Errors.Any(error => error.Code == "RoleNotFound");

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
}