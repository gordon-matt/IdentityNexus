namespace IdentityNexus;

/// <summary>
/// A tenant id for the current request. <see cref="None"/> means the host has no tenant
/// in this request, and IdentityNexus does not filter or stamp.
/// </summary>
public readonly struct TenantKey<TKey>
{
    /// <summary>
    /// <see langword="true"/> when this key was created with <see cref="Of"/>.
    /// <see cref="None"/> is <see langword="false"/>, including when <typeparamref name="TKey"/> is a value type whose default is a real id.
    /// </summary>
    public bool HasValue { get; private init; }

    /// <summary>The tenant id. The default of <typeparamref name="TKey"/> when <see cref="HasValue"/> is <see langword="false"/>.</summary>
    public TKey Value { get; private init; }

    /// <summary>No tenant. Queries are not filtered and new users or roles are not stamped.</summary>
    public static TenantKey<TKey> None => default;

    /// <summary>
    /// Creates a key that filters and stamps, including when <paramref name="value"/> is the default of <typeparamref name="TKey"/>.
    /// </summary>
    /// <param name="value">The tenant id to match and to write onto new users or roles.</param>
    /// <returns>A key whose <see cref="HasValue"/> is <see langword="true"/>.</returns>
    public static TenantKey<TKey> Of(TKey value) => new() { HasValue = true, Value = value };
}

/// <summary>Creates a <see cref="TenantKey{TKey}"/> from a nullable id.</summary>
public static class TenantKey
{
    /// <summary>
    /// Returns <see cref="TenantKey{TKey}.None"/> when <paramref name="value"/> is <see langword="null"/>, and <see cref="TenantKey{TKey}.Of"/> otherwise.
    /// </summary>
    /// <typeparam name="TKey">The tenant id type.</typeparam>
    /// <param name="value">The tenant id, or <see langword="null"/> when this request has no tenant.</param>
    /// <returns>A key that filters and stamps, or <see cref="TenantKey{TKey}.None"/>.</returns>
    public static TenantKey<TKey?> OfNullable<TKey>(TKey? value)
        where TKey : struct
        => value is null ? default : TenantKey<TKey?>.Of(value);
}