using System.ComponentModel.DataAnnotations;

namespace ADOWikiAutoUpdate.Core.Configuration;

/// <summary>
/// Configuration for webhook security and validation.
/// </summary>
public sealed class WebhookSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Webhook";

    /// <summary>
    /// The shared secret for webhook signature validation.
    /// If set, incoming webhooks must include valid HMAC signature.
    /// </summary>
    public string? SharedSecret { get; set; }

    /// <summary>
    /// List of allowed target branches for triggering wiki updates.
    /// Empty list means all branches are allowed.
    /// Example: ["refs/heads/main", "refs/heads/master"]
    /// </summary>
    public List<string> AllowedTargetBranches { get; set; } = ["refs/heads/main", "refs/heads/master"];

    /// <summary>
    /// List of repository names to include. Empty means all repositories.
    /// </summary>
    public List<string> IncludedRepositories { get; set; } = [];

    /// <summary>
    /// List of repository names to exclude.
    /// </summary>
    public List<string> ExcludedRepositories { get; set; } = [];

    /// <summary>
    /// Whether to validate the webhook signature.
    /// </summary>
    public bool ValidateSignature { get; set; } = true;

    /// <summary>
    /// Maximum payload size in bytes (default 1MB).
    /// </summary>
    [Range(1024, 10485760, ErrorMessage = "Max payload size must be between 1KB and 10MB")]
    public int MaxPayloadSizeBytes { get; set; } = 1048576;

    /// <summary>
    /// Whether to process only completed (merged) PRs.
    /// </summary>
    public bool OnlyCompletedPullRequests { get; set; } = true;

    /// <summary>
    /// Labels that must be present to trigger wiki update (empty means no filter).
    /// </summary>
    public List<string> RequiredLabels { get; set; } = [];

    /// <summary>
    /// Labels that will prevent wiki update.
    /// </summary>
    public List<string> ExcludedLabels { get; set; } = ["no-wiki", "skip-release-notes"];

    /// <summary>
    /// Patterns in PR title that will skip wiki update.
    /// Example: ["[skip-wiki]", "[no-wiki]", "[SkipWikiWrite]"]
    /// </summary>
    public List<string> SkipTitlePatterns { get; set; } = ["[skip-wiki]", "[no-wiki]"];

    /// <summary>
    /// When true, skips writing to wiki (dry-run mode).
    /// Useful for testing webhook processing without updating the wiki.
    /// </summary>
    public bool SkipWikiWrite { get; set; } = false;
}
