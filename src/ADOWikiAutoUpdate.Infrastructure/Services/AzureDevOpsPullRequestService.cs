using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ADOWikiAutoUpdate.Core.Configuration;
using ADOWikiAutoUpdate.Core.Interfaces;
using ADOWikiAutoUpdate.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ADOWikiAutoUpdate.Infrastructure.Services;

/// <summary>
/// Azure DevOps Pull Request service implementation.
/// </summary>
public sealed class AzureDevOpsPullRequestService : IPullRequestService
{
    private readonly HttpClient _httpClient;
    private readonly AzureDevOpsSettings _settings;
    private readonly ILogger<AzureDevOpsPullRequestService> _logger;
    private const string ApiVersion = "7.1";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public AzureDevOpsPullRequestService(
        HttpClient httpClient,
        IOptions<AzureDevOpsSettings> settings,
        ILogger<AzureDevOpsPullRequestService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;

        ConfigureHttpClient();
    }

    private void ConfigureHttpClient()
    {
        _httpClient.BaseAddress = new Uri(_settings.OrganizationUrl.TrimEnd('/') + "/");

        if (!_settings.UseManagedIdentity)
        {
            var credentials = Convert.ToBase64String(
                Encoding.ASCII.GetBytes($":{_settings.PersonalAccessToken}"));
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);
        }

        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
        _httpClient.Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
    }

    /// <inheritdoc />
    public async Task<PullRequest> GetPullRequestAsync(
        string project,
        string repositoryId,
        int pullRequestId,
        CancellationToken cancellationToken = default)
    {
        var url = $"{project}/_apis/git/repositories/{repositoryId}/pullRequests/{pullRequestId}?api-version={ApiVersion}";

        _logger.LogDebug("Getting pull request details from: {Url}", url);

        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var prData = JsonSerializer.Deserialize<PullRequestApiResponse>(content, JsonOptions)
            ?? throw new InvalidOperationException("Failed to deserialize pull request response");

        var workItems = await GetLinkedWorkItemsAsync(project, repositoryId, pullRequestId, cancellationToken);

        return new PullRequest
        {
            Id = prData.PullRequestId,
            Title = prData.Title ?? "Untitled",
            Description = prData.Description,
            SourceBranch = prData.SourceRefName ?? "",
            TargetBranch = prData.TargetRefName ?? "",
            Author = prData.CreatedBy?.DisplayName ?? "Unknown",
            AuthorEmail = prData.CreatedBy?.UniqueName,
            CreatedDate = prData.CreationDate,
            CompletedDate = prData.ClosedDate,
            RepositoryName = prData.Repository?.Name ?? "Unknown",
            ProjectName = project,
            Url = prData.Url ?? "",
            MergeCommitId = prData.LastMergeCommit?.CommitId,
            LinkedWorkItems = workItems,
            Reviewers = MapReviewers(prData.Reviewers),
            Labels = prData.Labels?.Where(l => l.Active).Select(l => l.Name ?? "").ToList() ?? []
        };
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkItem>> GetLinkedWorkItemsAsync(
        string project,
        string repositoryId,
        int pullRequestId,
        CancellationToken cancellationToken = default)
    {
        var url = $"{project}/_apis/git/repositories/{repositoryId}/pullRequests/{pullRequestId}/workitems?api-version={ApiVersion}";

        _logger.LogDebug("Getting linked work items from: {Url}", url);

        try
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Failed to get linked work items. Status: {StatusCode}",
                    response.StatusCode);
                return [];
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var workItemRefs = JsonSerializer.Deserialize<WorkItemRefsResponse>(content, JsonOptions);

            if (workItemRefs?.Value == null || workItemRefs.Value.Count == 0)
            {
                return [];
            }

            // Get full work item details
            var workItemIds = workItemRefs.Value.Select(w => w.Id).ToList();
            return await GetWorkItemDetailsAsync(project, workItemIds, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting linked work items for PR #{PullRequestId}", pullRequestId);
            return [];
        }
    }

    private async Task<IReadOnlyList<WorkItem>> GetWorkItemDetailsAsync(
        string project,
        List<int> workItemIds,
        CancellationToken cancellationToken)
    {
        if (workItemIds.Count == 0)
            return [];

        var ids = string.Join(",", workItemIds);
        var url = $"{project}/_apis/wit/workitems?ids={ids}&api-version={ApiVersion}";

        _logger.LogDebug("Getting work item details for IDs: {Ids}", ids);

        try
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var workItemsResponse = JsonSerializer.Deserialize<WorkItemsResponse>(content, JsonOptions);

            return workItemsResponse?.Value?.Select(MapWorkItem).ToList() ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting work item details");
            return [];
        }
    }

    private static WorkItem MapWorkItem(WorkItemApiResponse wi)
    {
        var fields = wi.Fields ?? new Dictionary<string, JsonElement>();

        return new WorkItem
        {
            Id = wi.Id,
            Title = GetStringField(fields, "System.Title") ?? "Untitled",
            Type = GetStringField(fields, "System.WorkItemType") ?? "Unknown",
            State = GetStringField(fields, "System.State"),
            Url = wi.Url ?? "",
            AssignedTo = GetStringField(fields, "System.AssignedTo.displayName"),
            Priority = GetIntField(fields, "Microsoft.VSTS.Common.Priority"),
            Tags = GetStringField(fields, "System.Tags")?.Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim()).ToList() ?? []
        };
    }

    private static string? GetStringField(Dictionary<string, JsonElement> fields, string fieldName)
    {
        if (fields.TryGetValue(fieldName, out var value))
        {
            if (value.ValueKind == JsonValueKind.String)
                return value.GetString();
            if (value.ValueKind == JsonValueKind.Object && 
                value.TryGetProperty("displayName", out var displayName))
                return displayName.GetString();
        }
        return null;
    }

    private static int? GetIntField(Dictionary<string, JsonElement> fields, string fieldName)
    {
        if (fields.TryGetValue(fieldName, out var value) && 
            value.ValueKind == JsonValueKind.Number)
        {
            return value.GetInt32();
        }
        return null;
    }

    private static IReadOnlyList<Reviewer> MapReviewers(List<ReviewerApiResponse>? reviewers)
    {
        if (reviewers == null)
            return [];

        return reviewers.Select(r => new Reviewer
        {
            Id = r.Id ?? "",
            DisplayName = r.DisplayName ?? "Unknown",
            Vote = r.Vote,
            IsRequired = r.IsRequired
        }).ToList();
    }

    #region API Response Models

    private sealed class PullRequestApiResponse
    {
        [JsonPropertyName("pullRequestId")]
        public int PullRequestId { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("sourceRefName")]
        public string? SourceRefName { get; set; }

        [JsonPropertyName("targetRefName")]
        public string? TargetRefName { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("createdBy")]
        public IdentityApiResponse? CreatedBy { get; set; }

        [JsonPropertyName("creationDate")]
        public DateTimeOffset CreationDate { get; set; }

        [JsonPropertyName("closedDate")]
        public DateTimeOffset? ClosedDate { get; set; }

        [JsonPropertyName("repository")]
        public RepositoryApiResponse? Repository { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("lastMergeCommit")]
        public CommitApiResponse? LastMergeCommit { get; set; }

        [JsonPropertyName("reviewers")]
        public List<ReviewerApiResponse>? Reviewers { get; set; }

        [JsonPropertyName("labels")]
        public List<LabelApiResponse>? Labels { get; set; }
    }

    private sealed class IdentityApiResponse
    {
        [JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        [JsonPropertyName("uniqueName")]
        public string? UniqueName { get; set; }

        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }

    private sealed class RepositoryApiResponse
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    private sealed class CommitApiResponse
    {
        [JsonPropertyName("commitId")]
        public string? CommitId { get; set; }
    }

    private sealed class ReviewerApiResponse
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        [JsonPropertyName("vote")]
        public int Vote { get; set; }

        [JsonPropertyName("isRequired")]
        public bool IsRequired { get; set; }
    }

    private sealed class LabelApiResponse
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("active")]
        public bool Active { get; set; }
    }

    private sealed class WorkItemRefsResponse
    {
        [JsonPropertyName("value")]
        public List<WorkItemRefApiResponse>? Value { get; set; }
    }

    private sealed class WorkItemRefApiResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }

    private sealed class WorkItemsResponse
    {
        [JsonPropertyName("value")]
        public List<WorkItemApiResponse>? Value { get; set; }
    }

    private sealed class WorkItemApiResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("fields")]
        public Dictionary<string, JsonElement>? Fields { get; set; }
    }

    #endregion
}
