using ADOWikiAutoUpdate.Core.Models;

namespace ADOWikiAutoUpdate.Core.Interfaces;

/// <summary>
/// Service for generating AI-powered content from code changes.
/// </summary>
public interface IAIContentService
{
    /// <summary>
    /// Gets whether AI content generation is enabled.
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// Generates AI-powered content summary from pull request and code changes.
    /// </summary>
    /// <param name="pullRequest">The pull request data.</param>
    /// <param name="codeChanges">The code changes from the PR.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>AI-generated content or null if generation fails.</returns>
    Task<AIGeneratedContent?> GenerateContentAsync(
        PullRequest pullRequest,
        PullRequestChanges? codeChanges,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents AI-generated content for a pull request.
/// </summary>
public sealed record AIGeneratedContent
{
    /// <summary>
    /// A brief summary of the changes (1-2 sentences).
    /// </summary>
    public required string Summary { get; init; }

    /// <summary>
    /// A detailed description of what changed.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// List of key changes made in the PR.
    /// </summary>
    public required IReadOnlyList<string> KeyChanges { get; init; }

    /// <summary>
    /// The type of change (Feature, BugFix, Refactoring, etc.).
    /// </summary>
    public required string ChangeType { get; init; }

    /// <summary>
    /// Whether this change includes breaking changes.
    /// </summary>
    public bool HasBreakingChanges { get; init; }

    /// <summary>
    /// Description of breaking changes, if any.
    /// </summary>
    public string? BreakingChangesDescription { get; init; }

    /// <summary>
    /// Technical notes about the implementation.
    /// </summary>
    public string? TechnicalNotes { get; init; }
}
