namespace IdentityNexus.Services.Extensibility;

/// <summary>Passes a change to every registered <see cref="IIdentityChangeObserver"/>.</summary>
public sealed class IdentityChangeNotifier(
    IEnumerable<IIdentityChangeObserver> observers,
    ILogger<IdentityChangeNotifier> logger)
{
    /// <summary>
    /// Tells every registered observer about the change. A blank <paramref name="id"/> does nothing.
    /// </summary>
    /// <param name="kind">Whether the change is a user or a role.</param>
    /// <param name="id">The user or role id. <see langword="null"/> or whitespace skips every observer.</param>
    /// <param name="type">Whether the record was created, updated, or deleted.</param>
    /// <param name="cancellationToken">Token passed to each observer.</param>
    /// <returns>A task that completes after every observer has been called.</returns>
    /// <remarks>
    /// An observer that throws is logged, and the remaining observers are still called.
    /// The saved change is not undone.
    /// </remarks>
    public async Task NotifyAsync(IdentitySubjectKind kind, string? id, IdentityChangeType type, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return;
        }

        var change = new IdentityChange(kind, id, type);
        foreach (var observer in observers)
        {
            try
            {
                await observer.OnChangedAsync(change, cancellationToken);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "{Observer} failed on {Kind} {Id} ({ChangeType}).", observer.GetType().Name, kind, id, type);
            }
        }
    }
}