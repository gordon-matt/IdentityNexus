namespace IdentityNexus.Services.Extensibility;

/// <summary>Whether a change, or an editor section, is about a user or a role.</summary>
public enum IdentitySubjectKind
{
    /// <summary>The change or editor section is about a user.</summary>
    User,

    /// <summary>The change or editor section is about a role.</summary>
    Role,
}

/// <summary>What IdentityNexus just did to a user or role.</summary>
public enum IdentityChangeType
{
    /// <summary>The user or role was created. A later phone, role, or claim failure can still carry this type.</summary>
    Created,

    /// <summary>The user or role was updated. A failure part way through can still carry this type.</summary>
    Updated,

    /// <summary>The user or role was deleted. Observers are told only after the delete succeeds.</summary>
    Deleted,
}

/// <summary>A user or role that IdentityNexus has just written.</summary>
/// <param name="Kind">Whether <see cref="Id"/> is a user or a role.</param>
/// <param name="Id">The user or role id. The notifier does not deliver a blank id.</param>
/// <param name="Type">Whether the record was created, updated, or deleted.</param>
public sealed record IdentityChange(IdentitySubjectKind Kind, string Id, IdentityChangeType Type);

/// <summary>
/// Told about every user or role IdentityNexus creates, updates or deletes, after the change is saved.
/// Lets a host react without IdentityNexus knowing why: clear a cache, write an audit entry, sync another system.
/// A failure is logged and does not undo the change.
/// </summary>
public interface IIdentityChangeObserver
{
    /// <summary>
    /// Runs after the user or role has been saved. A thrown exception is logged and does not undo the change.
    /// </summary>
    /// <param name="change">The user or role that was written, and what happened to it.</param>
    /// <param name="cancellationToken">Token that cancels this observer. Later observers are still called.</param>
    /// <returns>A task that completes when the observer has finished.</returns>
    Task OnChangedAsync(IdentityChange change, CancellationToken cancellationToken = default);
}