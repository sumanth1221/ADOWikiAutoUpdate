using ADOWikiAutoUpdate.Core.Models;

namespace ADOWikiAutoUpdate.Core.Interfaces;

/// <summary>
/// Service for generating wiki content from pull request data.
/// </summary>
public interface IWikiContentGenerator
{
    /// <summary>
    /// Generates markdown content for a wiki entry.
    /// </summary>
    /// <param name="pullRequest">The pull request to generate content for.</param>
    /// <returns>The generated markdown content.</returns>
    string GenerateContent(PullRequest pullRequest);

    /// <summary>
    /// Generates the wiki page path based on configuration and PR data.
    /// </summary>
    /// <param name="pullRequest">The pull request.</param>
    /// <returns>The wiki page path.</returns>
    string GeneratePagePath(PullRequest pullRequest);

    /// <summary>
    /// Merges new content with existing page content.
    /// </summary>
    /// <param name="existingContent">The existing page content.</param>
    /// <param name="newContent">The new content to add.</param>
    /// <param name="sectionHeader">Optional section header.</param>
    /// <param name="addAtTop">Whether to add at the top or bottom.</param>
    /// <returns>The merged content.</returns>
    string MergeContent(string? existingContent, string newContent, string? sectionHeader, bool addAtTop);
}
