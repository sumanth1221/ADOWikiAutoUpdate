using ADOWikiAutoUpdate.Core.Models;

namespace ADOWikiAutoUpdate.Core.Interfaces;

/// <summary>
/// Service for retrieving Pull Request details from Azure DevOps.
/// </summary>
public interface IPullRequestService
{
    /// <summary>
    /// Gets detailed information about a pull request.
    /// </summary>
    /// <param name="project">The project name.</param>
    /// <param name="repositoryId">The repository ID or name.</param>
    /// <param name="pullRequestId">The pull request ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The pull request details.</returns>
    Task<PullRequest> GetPullRequestAsync(
        string project,
        string repositoryId,
        int pullRequestId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets work items linked to a pull request.
    /// </summary>
    /// <param name="project">The project name.</param>
    /// <param name="repositoryId">The repository ID or name.</param>
    /// <param name="pullRequestId">The pull request ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of linked work items.</returns>
    Task<IReadOnlyList<WorkItem>> GetLinkedWorkItemsAsync(
        string project,
        string repositoryId,
        int pullRequestId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the code changes (commits and file changes) for a pull request.
    /// </summary>
    /// <param name="project">The project name.</param>
    /// <param name="repositoryId">The repository ID or name.</param>
    /// <param name="pullRequestId">The pull request ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The code changes for the PR.</returns>
    Task<PullRequestChanges> GetPullRequestChangesAsync(
        string project,
        string repositoryId,
        int pullRequestId,
        CancellationToken cancellationToken = default);
}
