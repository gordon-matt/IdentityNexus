using Microsoft.Extensions.Localization;

namespace IdentityNexus.Services;

/// <summary>Reads messages and success from an <see cref="IResult"/>.</summary>
public static class ResultExtensions
{
    /// <summary>
    /// Returns whether <paramref name="result"/> completed without an error status.
    /// </summary>
    /// <param name="result">The result to test.</param>
    /// <returns>
    /// <see langword="true"/> when the status is <see cref="ResultStatus.Ok"/>, <see cref="ResultStatus.Created"/>,
    /// or <see cref="ResultStatus.NoContent"/>.
    /// </returns>
    public static bool IsSuccessStatus(this IResult result) =>
        result.Status is ResultStatus.Ok or ResultStatus.Created or ResultStatus.NoContent;

    /// <summary>
    /// Re-shapes a failed result as <see cref="Result{TTo}"/>, keeping the status and messages.
    /// A success has no value to carry, so it throws.
    /// </summary>
    /// <typeparam name="TTo">The value type of the returned result. No value is produced.</typeparam>
    /// <param name="result">The failed result to copy.</param>
    /// <returns>A failed result of <typeparamref name="TTo"/> with the same status and messages.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="result"/> is a success status.</exception>
    /// <remarks>
    /// <see cref="ResultStatus.Invalid"/> copies validation errors. Every other recognized failure copies
    /// <see cref="IResult.Errors"/>. An unrecognized status becomes <see cref="ResultStatus.Error"/>.
    /// </remarks>
    public static Result<TTo> To<TTo>(this IResult result)
    {
        if (result.IsSuccessStatus())
        {
            throw new InvalidOperationException(
                $"{nameof(To)} propagates failures. A successful result has no value to convert into Result<{typeof(TTo).Name}>.");
        }

        string[] errors = result.Errors?.ToArray() ?? [];

        return result.Status switch
        {
            ResultStatus.NotFound => Result<TTo>.NotFound(errors),
            ResultStatus.Forbidden => Result<TTo>.Forbidden(errors),
            ResultStatus.Unauthorized => Result<TTo>.Unauthorized(errors),
            ResultStatus.Invalid => Result<TTo>.Invalid([.. result.ValidationErrors ?? []]),
            ResultStatus.Conflict => Result<TTo>.Conflict(errors),
            ResultStatus.Unavailable => Result<TTo>.Unavailable(errors),
            ResultStatus.CriticalError => Result<TTo>.CriticalError(errors),
            _ => Result<TTo>.Error(new ErrorList(errors)),
        };
    }

    private static readonly IStringLocalizer Packs = new LanguagePackLocalizer([]);

    /// <summary>
    /// Returns the messages to show for <paramref name="result"/>.
    /// Validation messages come first, then error messages. Blank messages are skipped.
    /// </summary>
    /// <param name="result">The result whose messages are shown.</param>
    /// <returns>
    /// The collected messages. A success with none returns an empty list.
    /// A failure with none returns one sentence for the status, in the invariant English.
    /// </returns>
    /// <remarks>
    /// Not found, forbidden, conflict, and invalid each have their own sentence.
    /// Every other failure, including unauthorized, uses the generic sentence.
    /// </remarks>
    public static IReadOnlyList<string> GetDisplayMessages(this IResult result) =>
        result.GetDisplayMessages(localizer: null);

    /// <summary>
    /// Returns the messages to show for <paramref name="result"/>.
    /// Validation messages come first, then error messages. Blank messages are skipped.
    /// A failure that has no message of its own uses <paramref name="localizer"/>, then the invariant English.
    /// </summary>
    /// <param name="result">The result whose messages are shown.</param>
    /// <param name="localizer">The host localizer. <see langword="null"/> uses the invariant English.</param>
    /// <returns>The collected messages.</returns>
    public static IReadOnlyList<string> GetDisplayMessages(this IResult result, IStringLocalizer? localizer)
    {
        var messages = new List<string>();

        if (result.ValidationErrors is not null)
        {
            messages.AddRange(result.ValidationErrors
                .Select(error => error.ErrorMessage)
                .Where(message => !string.IsNullOrWhiteSpace(message))!);
        }

        if (result.Errors is not null)
        {
            messages.AddRange(result.Errors.Where(error => !string.IsNullOrWhiteSpace(error)));
        }

        if (messages.Count == 0 && !result.IsSuccessStatus())
        {
            messages.Add(result.Status switch
            {
                ResultStatus.NotFound => (localizer ?? Packs)[IdentityNexusStrings.Errors.RecordNotFound],
                ResultStatus.Forbidden => (localizer ?? Packs)[IdentityNexusStrings.Errors.Forbidden],
                ResultStatus.Conflict => (localizer ?? Packs)[IdentityNexusStrings.Errors.Conflict],
                ResultStatus.Invalid => (localizer ?? Packs)[IdentityNexusStrings.Errors.Invalid],
                _ => (localizer ?? Packs)[IdentityNexusStrings.Errors.Generic],
            });
        }

        return messages;
    }
}