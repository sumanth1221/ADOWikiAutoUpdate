namespace ADOWikiAutoUpdate.Core.Models;

/// <summary>
/// Result of a wiki update operation.
/// </summary>
public sealed record WikiUpdateResult
{
    /// <summary>
    /// Whether the update was successful.
    /// </summary>
    public required bool IsSuccess { get; init; }

    /// <summary>
    /// The path that was updated.
    /// </summary>
    public required string WikiPath { get; init; }

    /// <summary>
    /// The ETag/version after the update.
    /// </summary>
    public string? ETag { get; init; }

    /// <summary>
    /// Error message if the update failed.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// The pull request ID that triggered this update.
    /// </summary>
    public int PullRequestId { get; init; }

    /// <summary>
    /// Timestamp of the update.
    /// </summary>
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    public static WikiUpdateResult Success(string wikiPath, int pullRequestId, string? eTag = null) =>
        new()
        {
            IsSuccess = true,
            WikiPath = wikiPath,
            PullRequestId = pullRequestId,
            ETag = eTag
        };

    /// <summary>
    /// Creates a failed result.
    /// </summary>
    public static WikiUpdateResult Failure(string wikiPath, int pullRequestId, string errorMessage) =>
        new()
        {
            IsSuccess = false,
            WikiPath = wikiPath,
            PullRequestId = pullRequestId,
            ErrorMessage = errorMessage
        };
}
