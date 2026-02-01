using ADOWikiAutoUpdate.Core.Configuration;
using ADOWikiAutoUpdate.Core.Interfaces;
using ADOWikiAutoUpdate.Core.Models;
using ADOWikiAutoUpdate.Core.Models.Webhooks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ADOWikiAutoUpdate.Core.Services;

/// <summary>
/// Processes pull request webhooks and updates the wiki.
/// </summary>
public sealed class WebhookProcessor : IWebhookProcessor
{
    private readonly IWikiService _wikiService;
    private readonly IPullRequestService _pullRequestService;
    private readonly IWikiContentGenerator _contentGenerator;
    private readonly WikiSettings _wikiSettings;
    private readonly WebhookSettings _webhookSettings;
    private readonly ILogger<WebhookProcessor> _logger;

    public WebhookProcessor(
        IWikiService wikiService,
        IPullRequestService pullRequestService,
        IWikiContentGenerator contentGenerator,
        IOptions<WikiSettings> wikiSettings,
        IOptions<WebhookSettings> webhookSettings,
        ILogger<WebhookProcessor> logger)
    {
        _wikiService = wikiService;
        _pullRequestService = pullRequestService;
        _contentGenerator = contentGenerator;
        _wikiSettings = wikiSettings.Value;
        _webhookSettings = webhookSettings.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<WikiUpdateResult> ProcessPullRequestCompletedAsync(
        PullRequestCompletedPayload payload,
        CancellationToken cancellationToken = default)
    {
        var resource = payload.Resource;
        
        if (resource == null)
        {
            _logger.LogWarning("Webhook payload has no resource");
            return WikiUpdateResult.Failure("", 0, "Webhook payload has no resource");
        }

        var pullRequestId = resource.PullRequestId;
        var projectName = resource.Repository?.Project?.Name ?? _wikiSettings.WikiProject;
        var repositoryName = resource.Repository?.Name ?? "Unknown";

        _logger.LogInformation(
            "Processing PR completed webhook for PR #{PullRequestId} in {Repository}",
            pullRequestId,
            repositoryName);

        try
        {
            // Get full PR details including work items
            var pullRequest = await GetPullRequestWithWorkItemsAsync(
                payload,
                cancellationToken);

            // Generate content
            var content = _contentGenerator.GenerateContent(pullRequest);
            var pagePath = _contentGenerator.GeneratePagePath(pullRequest);

            _logger.LogDebug("Generated wiki content for path: {WikiPath}", pagePath);

            // Get existing page content if any
            var existingPage = await _wikiService.GetPageContentAsync(
                _wikiSettings.WikiProject,
                _wikiSettings.WikiName,
                pagePath,
                cancellationToken);

            // Merge content
            var mergedContent = _contentGenerator.MergeContent(
                existingPage?.Content,
                content,
                GetSectionHeader(pullRequest),
                _wikiSettings.NewestFirst);

            // Update wiki
            var result = await _wikiService.CreateOrUpdatePageAsync(
                _wikiSettings.WikiProject,
                _wikiSettings.WikiName,
                pagePath,
                mergedContent,
                existingPage?.ETag,
                cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation(
                    "Successfully updated wiki for PR #{PullRequestId} at {WikiPath}",
                    pullRequestId,
                    pagePath);
            }
            else
            {
                _logger.LogError(
                    "Failed to update wiki for PR #{PullRequestId}: {Error}",
                    pullRequestId,
                    result.ErrorMessage);
            }

            return result with { PullRequestId = pullRequestId };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing webhook for PR #{PullRequestId}", pullRequestId);
            return WikiUpdateResult.Failure("", pullRequestId, ex.Message);
        }
    }

    /// <inheritdoc />
    public bool ShouldProcess(PullRequestCompletedPayload payload)
    {
        var resource = payload.Resource;
        
        if (resource == null)
        {
            _logger.LogDebug("Skipping: no resource in payload");
            return false;
        }

        // Check if PR is completed
        if (_webhookSettings.OnlyCompletedPullRequests &&
            !string.Equals(resource.Status, "completed", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogDebug("Skipping: PR status is {Status}, not completed", resource.Status);
            return false;
        }

        // Check target branch
        var targetBranch = resource.TargetRefName;
        if (_webhookSettings.AllowedTargetBranches.Count > 0 &&
            !_webhookSettings.AllowedTargetBranches.Contains(targetBranch, StringComparer.OrdinalIgnoreCase))
        {
            _logger.LogDebug("Skipping: target branch {Branch} is not in allowed list", targetBranch);
            return false;
        }

        // Check repository filters
        var repoName = resource.Repository?.Name;
        if (!string.IsNullOrEmpty(repoName))
        {
            if (_webhookSettings.ExcludedRepositories.Contains(repoName, StringComparer.OrdinalIgnoreCase))
            {
                _logger.LogDebug("Skipping: repository {Repository} is in excluded list", repoName);
                return false;
            }

            if (_webhookSettings.IncludedRepositories.Count > 0 &&
                !_webhookSettings.IncludedRepositories.Contains(repoName, StringComparer.OrdinalIgnoreCase))
            {
                _logger.LogDebug("Skipping: repository {Repository} is not in included list", repoName);
                return false;
            }
        }

        // Check label filters
        var labels = resource.Labels?.Select(l => l.Name ?? "").ToList() ?? [];
        
        if (_webhookSettings.ExcludedLabels.Count > 0 &&
            labels.Any(l => _webhookSettings.ExcludedLabels.Contains(l, StringComparer.OrdinalIgnoreCase)))
        {
            _logger.LogDebug("Skipping: PR has excluded label");
            return false;
        }

        if (_webhookSettings.RequiredLabels.Count > 0 &&
            !_webhookSettings.RequiredLabels.All(rl => labels.Contains(rl, StringComparer.OrdinalIgnoreCase)))
        {
            _logger.LogDebug("Skipping: PR missing required labels");
            return false;
        }

        return true;
    }

    private async Task<PullRequest> GetPullRequestWithWorkItemsAsync(
        PullRequestCompletedPayload payload,
        CancellationToken cancellationToken)
    {
        var resource = payload.Resource!;
        var projectName = resource.Repository?.Project?.Name ?? _wikiSettings.WikiProject;
        var repositoryId = resource.Repository?.Id ?? "";

        // Get linked work items
        var workItems = _wikiSettings.IncludeWorkItems
            ? await _pullRequestService.GetLinkedWorkItemsAsync(
                projectName,
                repositoryId,
                resource.PullRequestId,
                cancellationToken)
            : [];

        // Map webhook data to domain model
        return new PullRequest
        {
            Id = resource.PullRequestId,
            Title = resource.Title ?? "Untitled",
            Description = resource.Description,
            SourceBranch = resource.SourceRefName ?? "",
            TargetBranch = resource.TargetRefName ?? "",
            Author = resource.CreatedBy?.DisplayName ?? "Unknown",
            AuthorEmail = resource.CreatedBy?.UniqueName,
            CreatedDate = resource.CreationDate,
            CompletedDate = resource.ClosedDate,
            RepositoryName = resource.Repository?.Name ?? "Unknown",
            ProjectName = projectName,
            Url = resource.Links?.Web?.Href ?? resource.Url ?? "",
            MergeCommitId = resource.LastMergeCommit?.CommitId,
            LinkedWorkItems = workItems,
            Reviewers = MapReviewers(resource.Reviewers),
            Labels = resource.Labels?.Where(l => l.Active).Select(l => l.Name ?? "").ToList() ?? []
        };
    }

    private static IReadOnlyList<Reviewer> MapReviewers(List<ReviewerInfo>? reviewers)
    {
        if (reviewers == null)
            return [];

        return reviewers
            .Select(r => new Reviewer
            {
                Id = r.Id ?? "",
                DisplayName = r.DisplayName ?? "Unknown",
                Vote = r.Vote,
                IsRequired = r.IsRequired
            })
            .ToList();
    }

    private static string GetSectionHeader(PullRequest pullRequest)
    {
        // Extract feature name from source branch for a better header
        var sourceBranch = pullRequest.SourceBranch ?? "";
        
        // Remove refs/heads/ prefix
        if (sourceBranch.StartsWith("refs/heads/", StringComparison.OrdinalIgnoreCase))
        {
            sourceBranch = sourceBranch["refs/heads/".Length..];
        }

        // If it's a feature branch, create a header from the feature path
        if (sourceBranch.StartsWith("feature/", StringComparison.OrdinalIgnoreCase))
        {
            var featurePath = sourceBranch["feature/".Length..];
            var parts = featurePath.Split('/');
            
            if (parts.Length >= 2)
            {
                // e.g., "tool1/add-logging" -> "Tool1 - Add Logging"
                var toolName = ToTitleCase(parts[0]);
                var functionality = ToTitleCase(parts[^1]); // Last part
                return $"{toolName} - {functionality}";
            }
            else if (parts.Length == 1)
            {
                return ToTitleCase(parts[0]);
            }
        }

        // Fallback to repository-based header
        var completedDate = pullRequest.CompletedDate ?? DateTimeOffset.UtcNow;
        return $"Release Notes - {pullRequest.RepositoryName} ({completedDate:MMMM yyyy})";
    }

    private static string ToTitleCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        // Replace hyphens and underscores with spaces, then title case
        var words = input.Replace("-", " ", StringComparison.Ordinal).Replace("_", " ", StringComparison.Ordinal).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(" ", words.Select(w => char.ToUpperInvariant(w[0]) + w[1..].ToLowerInvariant()));
    }
}
