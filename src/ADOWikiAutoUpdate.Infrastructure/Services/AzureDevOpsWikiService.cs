using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ADOWikiAutoUpdate.Core.Configuration;
using ADOWikiAutoUpdate.Core.Interfaces;
using ADOWikiAutoUpdate.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ADOWikiAutoUpdate.Infrastructure.Services;

/// <summary>
/// Azure DevOps Wiki service implementation using REST API.
/// </summary>
public sealed class AzureDevOpsWikiService : IWikiService
{
    private readonly HttpClient _httpClient;
    private readonly AzureDevOpsSettings _settings;
    private readonly ILogger<AzureDevOpsWikiService> _logger;
    private const string ApiVersion = "7.1";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AzureDevOpsWikiService(
        HttpClient httpClient,
        IOptions<AzureDevOpsSettings> settings,
        ILogger<AzureDevOpsWikiService> logger)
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
    public async Task<(string Content, string ETag)?> GetPageContentAsync(
        string project,
        string wikiName,
        string pagePath,
        CancellationToken cancellationToken = default)
    {
        var encodedPath = Uri.EscapeDataString(pagePath);
        var url = $"{project}/_apis/wiki/wikis/{wikiName}/pages?path={encodedPath}&api-version={ApiVersion}&includeContent=true";

        _logger.LogDebug("Getting wiki page content from: {Url}", url);

        try
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogDebug("Wiki page not found: {Path}", pagePath);
                return null;
            }

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var page = JsonSerializer.Deserialize<WikiPageResponse>(content, JsonOptions);
            var eTag = response.Headers.ETag?.Tag ?? "";

            _logger.LogDebug("Retrieved existing wiki page content: {ContentLength} chars", page?.Content?.Length ?? 0);

            return (page?.Content ?? "", eTag);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogDebug("Wiki page not found: {Path}", pagePath);
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<WikiUpdateResult> CreateOrUpdatePageAsync(
        string project,
        string wikiName,
        string pagePath,
        string content,
        string? eTag = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Creating/updating wiki page at path: {Path}", pagePath);

        try
        {
            // Ensure all ancestor pages exist before creating the target page
            await EnsureAncestorPagesExistAsync(project, wikiName, pagePath, cancellationToken);

            var encodedPath = Uri.EscapeDataString(pagePath);
            var url = $"{project}/_apis/wiki/wikis/{wikiName}/pages?path={encodedPath}&api-version={ApiVersion}";

            var requestBody = new { content };
            var jsonContent = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = jsonContent
            };

            // Set ETag for optimistic concurrency
            if (!string.IsNullOrEmpty(eTag))
            {
                request.Headers.IfMatch.Add(new EntityTagHeaderValue(eTag));
            }

            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError(
                    "Failed to update wiki page. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode,
                    errorContent);

                return WikiUpdateResult.Failure(
                    pagePath,
                    0,
                    $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}");
            }

            var responseETag = response.Headers.ETag?.Tag;
            
            _logger.LogInformation("Successfully updated wiki page: {Path}", pagePath);
            return WikiUpdateResult.Success(pagePath, 0, responseETag);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating wiki page: {Path}", pagePath);
            return WikiUpdateResult.Failure(pagePath, 0, ex.Message);
        }
    }

    /// <summary>
    /// Ensures all ancestor pages exist for a given path.
    /// Creates them with placeholder content if they don't exist.
    /// </summary>
    private async Task EnsureAncestorPagesExistAsync(
        string project,
        string wikiName,
        string pagePath,
        CancellationToken cancellationToken)
    {
        var pathParts = pagePath.Trim('/').Split('/');
        
        // We need to create all parent pages (all except the last part)
        var currentPath = "";
        for (int i = 0; i < pathParts.Length - 1; i++)
        {
            currentPath += "/" + pathParts[i];
            
            // Check if page exists
            var existingPage = await GetPageContentAsync(project, wikiName, currentPath, cancellationToken);
            
            if (existingPage == null)
            {
                _logger.LogInformation("Creating ancestor page: {Path}", currentPath);
                
                // Create the ancestor page with placeholder content
                var ancestorContent = $"# {pathParts[i].Replace("-", " ")}\n\nThis page contains sub-pages.";
                await CreatePageDirectAsync(project, wikiName, currentPath, ancestorContent, cancellationToken);
            }
        }
    }

    /// <summary>
    /// Creates a page directly without recursively checking ancestors.
    /// Used for creating ancestor pages.
    /// </summary>
    private async Task CreatePageDirectAsync(
        string project,
        string wikiName,
        string pagePath,
        string content,
        CancellationToken cancellationToken)
    {
        var encodedPath = Uri.EscapeDataString(pagePath);
        var url = $"{project}/_apis/wiki/wikis/{wikiName}/pages?path={encodedPath}&api-version={ApiVersion}";

        var requestBody = new { content };
        var jsonContent = new StringContent(
            JsonSerializer.Serialize(requestBody),
            Encoding.UTF8,
            "application/json");

        var request = new HttpRequestMessage(HttpMethod.Put, url)
        {
            Content = jsonContent
        };

        var response = await _httpClient.SendAsync(request, cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation("Created ancestor page: {Path}", pagePath);
        }
        else
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning(
                "Failed to create ancestor page {Path}. Status: {StatusCode}, Error: {Error}",
                pagePath,
                response.StatusCode,
                errorContent);
        }
    }

    /// <inheritdoc />
    public async Task<bool> WikiExistsAsync(
        string project,
        string wikiName,
        CancellationToken cancellationToken = default)
    {
        var url = $"{project}/_apis/wiki/wikis/{wikiName}?api-version={ApiVersion}";

        try
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking wiki existence: {WikiName}", wikiName);
            return false;
        }
    }

    private sealed class WikiPageResponse
    {
        public string? Content { get; set; }
        public string? Path { get; set; }
        public int Order { get; set; }
        public bool IsParentPage { get; set; }
        public string? GitItemPath { get; set; }
        public List<object>? SubPages { get; set; }
        public string? Url { get; set; }
        public string? RemoteUrl { get; set; }
    }
}
