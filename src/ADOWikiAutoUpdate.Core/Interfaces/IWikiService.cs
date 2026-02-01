using ADOWikiAutoUpdate.Core.Models;

namespace ADOWikiAutoUpdate.Core.Interfaces;

/// <summary>
/// Service for interacting with Azure DevOps Wiki.
/// </summary>
public interface IWikiService
{
    /// <summary>
    /// Gets the current content of a wiki page.
    /// </summary>
    /// <param name="project">The project containing the wiki.</param>
    /// <param name="wikiName">The name of the wiki.</param>
    /// <param name="pagePath">The path to the page.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page content and ETag, or null if the page doesn't exist.</returns>
    Task<(string Content, string ETag)?> GetPageContentAsync(
        string project,
        string wikiName,
        string pagePath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates or updates a wiki page.
    /// </summary>
    /// <param name="project">The project containing the wiki.</param>
    /// <param name="wikiName">The name of the wiki.</param>
    /// <param name="pagePath">The path to the page.</param>
    /// <param name="content">The markdown content.</param>
    /// <param name="eTag">The ETag for optimistic concurrency (null for new pages).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result of the update operation.</returns>
    Task<WikiUpdateResult> CreateOrUpdatePageAsync(
        string project,
        string wikiName,
        string pagePath,
        string content,
        string? eTag = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a wiki exists.
    /// </summary>
    /// <param name="project">The project containing the wiki.</param>
    /// <param name="wikiName">The name of the wiki.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the wiki exists, false otherwise.</returns>
    Task<bool> WikiExistsAsync(
        string project,
        string wikiName,
        CancellationToken cancellationToken = default);
}
