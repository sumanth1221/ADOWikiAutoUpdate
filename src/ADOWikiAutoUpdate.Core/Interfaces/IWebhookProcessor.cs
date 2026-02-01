using ADOWikiAutoUpdate.Core.Models;
using ADOWikiAutoUpdate.Core.Models.Webhooks;

namespace ADOWikiAutoUpdate.Core.Interfaces;

/// <summary>
/// Service for processing pull request webhooks.
/// </summary>
public interface IWebhookProcessor
{
    /// <summary>
    /// Processes a pull request completed webhook.
    /// </summary>
    /// <param name="payload">The webhook payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result of processing.</returns>
    Task<WikiUpdateResult> ProcessPullRequestCompletedAsync(
        PullRequestCompletedPayload payload,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates if the webhook should be processed based on configuration.
    /// </summary>
    /// <param name="payload">The webhook payload.</param>
    /// <returns>True if the webhook should be processed.</returns>
    bool ShouldProcess(PullRequestCompletedPayload payload);
}
