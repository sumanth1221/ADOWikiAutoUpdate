namespace ADOWikiAutoUpdate.Core.Models;

/// <summary>
/// Represents a work item linked to a pull request.
/// </summary>
public sealed record WorkItem
{
    /// <summary>
    /// The unique identifier of the work item.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// The title of the work item.
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// The type of work item (e.g., Bug, User Story, Task, Feature).
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// The current state of the work item.
    /// </summary>
    public string? State { get; init; }

    /// <summary>
    /// The URL to the work item.
    /// </summary>
    public required string Url { get; init; }

    /// <summary>
    /// The assigned to user.
    /// </summary>
    public string? AssignedTo { get; init; }

    /// <summary>
    /// Priority of the work item.
    /// </summary>
    public int? Priority { get; init; }

    /// <summary>
    /// Tags associated with the work item.
    /// </summary>
    public IReadOnlyList<string> Tags { get; init; } = [];
}
