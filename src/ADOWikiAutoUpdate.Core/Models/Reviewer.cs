namespace ADOWikiAutoUpdate.Core.Models;

/// <summary>
/// Represents a reviewer of a pull request.
/// </summary>
public sealed record Reviewer
{
    /// <summary>
    /// The display name of the reviewer.
    /// </summary>
    public required string DisplayName { get; init; }

    /// <summary>
    /// The unique identifier of the reviewer.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The vote of the reviewer (-10 = rejected, -5 = waiting, 0 = no response, 5 = approved with suggestions, 10 = approved).
    /// </summary>
    public int Vote { get; init; }

    /// <summary>
    /// Whether the reviewer is required.
    /// </summary>
    public bool IsRequired { get; init; }
}
