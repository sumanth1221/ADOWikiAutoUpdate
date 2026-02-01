namespace ADOWikiAutoUpdate.Core.Models;

/// <summary>
/// Represents the content to be added to the wiki.
/// </summary>
public sealed record WikiUpdateContent
{
    /// <summary>
    /// The path in the wiki where the content should be added.
    /// </summary>
    public required string WikiPath { get; init; }

    /// <summary>
    /// The markdown content to add.
    /// </summary>
    public required string MarkdownContent { get; init; }

    /// <summary>
    /// The pull request this content is based on.
    /// </summary>
    public required PullRequest PullRequest { get; init; }

    /// <summary>
    /// Whether to append to existing content or replace.
    /// </summary>
    public bool AppendToExisting { get; init; } = true;

    /// <summary>
    /// The section header under which to add the content.
    /// </summary>
    public string? SectionHeader { get; init; }
}
