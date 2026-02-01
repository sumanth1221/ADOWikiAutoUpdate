using System.Text.Json.Serialization;

namespace ADOWikiAutoUpdate.Core.Models.Webhooks;

/// <summary>
/// Represents the Azure DevOps webhook payload for pull request completed events.
/// </summary>
public sealed class PullRequestCompletedPayload
{
    [JsonPropertyName("subscriptionId")]
    public string? SubscriptionId { get; set; }

    [JsonPropertyName("notificationId")]
    public int NotificationId { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("eventType")]
    public string? EventType { get; set; }

    [JsonPropertyName("publisherId")]
    public string? PublisherId { get; set; }

    [JsonPropertyName("message")]
    public WebhookMessage? Message { get; set; }

    [JsonPropertyName("detailedMessage")]
    public WebhookMessage? DetailedMessage { get; set; }

    [JsonPropertyName("resource")]
    public PullRequestResource? Resource { get; set; }

    [JsonPropertyName("resourceVersion")]
    public string? ResourceVersion { get; set; }

    [JsonPropertyName("resourceContainers")]
    public ResourceContainers? ResourceContainers { get; set; }

    [JsonPropertyName("createdDate")]
    public DateTimeOffset CreatedDate { get; set; }
}

public sealed class WebhookMessage
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("html")]
    public string? Html { get; set; }

    [JsonPropertyName("markdown")]
    public string? Markdown { get; set; }
}

public sealed class PullRequestResource
{
    [JsonPropertyName("repository")]
    public RepositoryInfo? Repository { get; set; }

    [JsonPropertyName("pullRequestId")]
    public int PullRequestId { get; set; }

    [JsonPropertyName("codeReviewId")]
    public int CodeReviewId { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("createdBy")]
    public IdentityInfo? CreatedBy { get; set; }

    [JsonPropertyName("creationDate")]
    public DateTimeOffset CreationDate { get; set; }

    [JsonPropertyName("closedDate")]
    public DateTimeOffset? ClosedDate { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("sourceRefName")]
    public string? SourceRefName { get; set; }

    [JsonPropertyName("targetRefName")]
    public string? TargetRefName { get; set; }

    [JsonPropertyName("mergeStatus")]
    public string? MergeStatus { get; set; }

    [JsonPropertyName("mergeId")]
    public string? MergeId { get; set; }

    [JsonPropertyName("lastMergeSourceCommit")]
    public CommitInfo? LastMergeSourceCommit { get; set; }

    [JsonPropertyName("lastMergeTargetCommit")]
    public CommitInfo? LastMergeTargetCommit { get; set; }

    [JsonPropertyName("lastMergeCommit")]
    public CommitInfo? LastMergeCommit { get; set; }

    [JsonPropertyName("reviewers")]
    public List<ReviewerInfo>? Reviewers { get; set; }

    [JsonPropertyName("labels")]
    public List<LabelInfo>? Labels { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("_links")]
    public PullRequestLinks? Links { get; set; }
}

public sealed class RepositoryInfo
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("project")]
    public ProjectInfo? Project { get; set; }

    [JsonPropertyName("defaultBranch")]
    public string? DefaultBranch { get; set; }

    [JsonPropertyName("remoteUrl")]
    public string? RemoteUrl { get; set; }
}

public sealed class ProjectInfo
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("state")]
    public string? State { get; set; }
}

public sealed class IdentityInfo
{
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("uniqueName")]
    public string? UniqueName { get; set; }

    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; set; }
}

public sealed class CommitInfo
{
    [JsonPropertyName("commitId")]
    public string? CommitId { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public sealed class ReviewerInfo
{
    [JsonPropertyName("reviewerUrl")]
    public string? ReviewerUrl { get; set; }

    [JsonPropertyName("vote")]
    public int Vote { get; set; }

    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("uniqueName")]
    public string? UniqueName { get; set; }

    [JsonPropertyName("isRequired")]
    public bool IsRequired { get; set; }
}

public sealed class LabelInfo
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("active")]
    public bool Active { get; set; }
}

public sealed class PullRequestLinks
{
    [JsonPropertyName("web")]
    public LinkInfo? Web { get; set; }

    [JsonPropertyName("workItems")]
    public LinkInfo? WorkItems { get; set; }
}

public sealed class LinkInfo
{
    [JsonPropertyName("href")]
    public string? Href { get; set; }
}

public sealed class ResourceContainers
{
    [JsonPropertyName("collection")]
    public ContainerInfo? Collection { get; set; }

    [JsonPropertyName("account")]
    public ContainerInfo? Account { get; set; }

    [JsonPropertyName("project")]
    public ContainerInfo? Project { get; set; }
}

public sealed class ContainerInfo
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("baseUrl")]
    public string? BaseUrl { get; set; }
}
