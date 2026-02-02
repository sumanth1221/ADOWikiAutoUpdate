namespace ADOWikiAutoUpdate.Core.Models;

/// <summary>
/// Represents the changes made in a pull request.
/// </summary>
public sealed class PullRequestChanges
{
    /// <summary>
    /// List of commits in the PR.
    /// </summary>
    public IReadOnlyList<CommitInfo> Commits { get; init; } = [];

    /// <summary>
    /// List of file changes in the PR.
    /// </summary>
    public IReadOnlyList<FileChange> FileChanges { get; init; } = [];

    /// <summary>
    /// Total number of files changed.
    /// </summary>
    public int TotalFilesChanged => FileChanges.Count;

    /// <summary>
    /// Total lines added across all files.
    /// </summary>
    public int TotalLinesAdded => FileChanges.Sum(f => f.LinesAdded);

    /// <summary>
    /// Total lines deleted across all files.
    /// </summary>
    public int TotalLinesDeleted => FileChanges.Sum(f => f.LinesDeleted);
}

/// <summary>
/// Represents information about a commit.
/// </summary>
public sealed class CommitInfo
{
    /// <summary>
    /// The commit ID (SHA).
    /// </summary>
    public required string CommitId { get; init; }

    /// <summary>
    /// The commit message.
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    /// The author of the commit.
    /// </summary>
    public required string Author { get; init; }

    /// <summary>
    /// When the commit was created.
    /// </summary>
    public DateTimeOffset CommitDate { get; init; }
}

/// <summary>
/// Represents a file change in a pull request.
/// </summary>
public sealed class FileChange
{
    /// <summary>
    /// The path of the file.
    /// </summary>
    public required string Path { get; init; }

    /// <summary>
    /// The type of change.
    /// </summary>
    public required FileChangeType ChangeType { get; init; }

    /// <summary>
    /// Number of lines added.
    /// </summary>
    public int LinesAdded { get; init; }

    /// <summary>
    /// Number of lines deleted.
    /// </summary>
    public int LinesDeleted { get; init; }

    /// <summary>
    /// The diff content (if available and within size limits).
    /// </summary>
    public string? DiffContent { get; init; }
}

/// <summary>
/// Type of file change.
/// </summary>
public enum FileChangeType
{
    Add,
    Edit,
    Delete,
    Rename
}
