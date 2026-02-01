namespace ADOWikiAutoUpdate.Core.Models;

/// <summary>
/// Represents a Pull Request with essential information for wiki updates.
/// </summary>
public sealed record PullRequest
{
    /// <summary>
    /// The unique identifier of the pull request.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// The title of the pull request.
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// The description/body of the pull request.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The source branch name.
    /// </summary>
    public required string SourceBranch { get; init; }

    /// <summary>
    /// The target branch name.
    /// </summary>
    public required string TargetBranch { get; init; }

    /// <summary>
    /// The author of the pull request.
    /// </summary>
    public required string Author { get; init; }

    /// <summary>
    /// The email of the author.
    /// </summary>
    public string? AuthorEmail { get; init; }

    /// <summary>
    /// The date when the PR was created.
    /// </summary>
    public required DateTimeOffset CreatedDate { get; init; }

    /// <summary>
    /// The date when the PR was completed/merged.
    /// </summary>
    public DateTimeOffset? CompletedDate { get; init; }

    /// <summary>
    /// The repository name.
    /// </summary>
    public required string RepositoryName { get; init; }

    /// <summary>
    /// The project name.
    /// </summary>
    public required string ProjectName { get; init; }

    /// <summary>
    /// The URL to the pull request.
    /// </summary>
    public required string Url { get; init; }

    /// <summary>
    /// List of work items linked to this PR.
    /// </summary>
    public IReadOnlyList<WorkItem> LinkedWorkItems { get; init; } = [];

    /// <summary>
    /// List of reviewers who approved the PR.
    /// </summary>
    public IReadOnlyList<Reviewer> Reviewers { get; init; } = [];

    /// <summary>
    /// Labels/tags associated with the PR.
    /// </summary>
    public IReadOnlyList<string> Labels { get; init; } = [];

    /// <summary>
    /// The merge commit ID if available.
    /// </summary>
    public string? MergeCommitId { get; init; }
}
