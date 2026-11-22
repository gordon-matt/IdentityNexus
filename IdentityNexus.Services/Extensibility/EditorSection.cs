namespace IdentityNexus.Services.Extensibility;

/// <summary>
/// A host component shown as an extra tab in the user or role editor.
/// Register one with <c>AddUserSection</c> or <c>AddRoleSection</c> from the IdentityNexus package.
/// </summary>
/// <param name="Title">The tab label. It is trimmed, and a blank title is rejected at registration.</param>
/// <param name="ComponentType">The component rendered in the tab.</param>
public sealed record EditorSection(string Title, Type ComponentType);