using Ardalis.Result;
using IdentityNexus.Services.Extensibility;
using Microsoft.AspNetCore.Components;

namespace IdentityNexus.Extensibility;

/// <summary>The user or role an editor section is showing.</summary>
/// <param name="Kind">Whether this section is editing a user or a role.</param>
/// <param name="Id"><see langword="null"/> while the user or role is being created. <see cref="IdentityNexusSection.SaveAsync"/> receives the new id.</param>
/// <param name="Name">The user name or role name as last saved. <see langword="null"/> while creating.</param>
public sealed record IdentitySubject(IdentitySubjectKind Kind, string? Id, string? Name)
{
    /// <summary><see langword="true"/> while <see cref="Id"/> is <see langword="null"/>, which is the create form.</summary>
    public bool IsNew => Id is null;
}

/// <summary>
/// Base for a host component shown as a tab in the user or role editor. IdentityNexus knows nothing about
/// what the section stores: a profile table, claims, settings in another system. The section loads its own
/// data and saves it when the editor's Save button runs.
/// </summary>
/// <remarks>
/// The section stays rendered while other tabs are open, so edits survive switching tabs.
/// A new instance is created for each user or role, so loading in <see cref="ComponentBase.OnInitializedAsync"/> is enough.
/// </remarks>
public abstract class IdentityNexusSection : ComponentBase
{
    /// <summary>The user or role this tab is editing. The editor sets it before the section is shown.</summary>
    [Parameter, EditorRequired]
    public IdentitySubject Subject { get; set; } = default!;

    /// <summary>
    /// Runs after the editor has saved its own fields. For a new user or role, <paramref name="id"/> is the id it was just given.
    /// Return a failed result to show its messages in the editor. The editor's own changes are already saved.
    /// </summary>
    /// <param name="id">The id of the user or role that was just saved.</param>
    /// <param name="cancellationToken">Token the section can use to cancel its own save. The editor does not pass one.</param>
    /// <returns>A successful result, or a failed result whose messages are shown under the section title.</returns>
    public abstract Task<Result> SaveAsync(string id, CancellationToken cancellationToken = default);
}