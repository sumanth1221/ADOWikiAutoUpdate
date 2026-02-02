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
/// AI content generation service using Azure OpenAI.
/// </summary>
public sealed class AzureAIContentService : IAIContentService
{
    private readonly AISettings _settings;
    private readonly HttpClient _httpClient;
    private readonly ILogger<AzureAIContentService> _logger;

    public AzureAIContentService(
        IOptions<AISettings> settings,
        HttpClient httpClient,
        ILogger<AzureAIContentService> logger)
    {
        _settings = settings.Value;
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public bool IsEnabled => _settings.Enabled && 
                             !string.IsNullOrEmpty(_settings.Endpoint) && 
                             !string.IsNullOrEmpty(_settings.ApiKey);

    /// <inheritdoc />
    public async Task<AIGeneratedContent?> GenerateContentAsync(
        PullRequest pullRequest,
        PullRequestChanges? codeChanges,
        CancellationToken cancellationToken = default)
    {
        if (!IsEnabled)
        {
            _logger.LogDebug("AI content generation is disabled");
            return null;
        }

        try
        {
            _logger.LogInformation("Generating AI content for PR #{PullRequestId}", pullRequest.Id);

            var prompt = BuildPrompt(pullRequest, codeChanges);
            var response = await CallAIServiceAsync(prompt, cancellationToken);

            if (string.IsNullOrEmpty(response))
            {
                _logger.LogWarning("Empty response from AI service");
                return null;
            }

            var content = ParseAIResponse(response);
            
            _logger.LogInformation("Successfully generated AI content for PR #{PullRequestId}", pullRequest.Id);
            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate AI content for PR #{PullRequestId}", pullRequest.Id);
            return null;
        }
    }

    private string BuildPrompt(PullRequest pullRequest, PullRequestChanges? codeChanges)
    {
        var sb = new StringBuilder();

        sb.AppendLine("Analyze the following pull request and generate a structured summary for a wiki page.");
        sb.AppendLine();
        sb.AppendLine("## Pull Request Details");
        sb.AppendLine($"- **Title**: {pullRequest.Title}");
        sb.AppendLine($"- **ID**: #{pullRequest.Id}");
        sb.AppendLine($"- **Author**: {pullRequest.Author}");
        sb.AppendLine($"- **Source Branch**: {pullRequest.SourceBranch}");
        sb.AppendLine($"- **Target Branch**: {pullRequest.TargetBranch}");
        
        if (!string.IsNullOrWhiteSpace(pullRequest.Description))
        {
            sb.AppendLine($"- **Description**: {pullRequest.Description}");
        }

        if (codeChanges != null)
        {
            sb.AppendLine();
            sb.AppendLine("## Code Changes Summary");
            sb.AppendLine($"- **Total Commits**: {codeChanges.Commits.Count}");
            sb.AppendLine($"- **Files Changed**: {codeChanges.TotalFilesChanged}");
            sb.AppendLine($"- **Lines Added**: +{codeChanges.TotalLinesAdded}");
            sb.AppendLine($"- **Lines Deleted**: -{codeChanges.TotalLinesDeleted}");

            if (codeChanges.Commits.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("### Commit Messages");
                foreach (var commit in codeChanges.Commits.Take(10))
                {
                    sb.AppendLine($"- {commit.Message}");
                }
            }

            if (codeChanges.FileChanges.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("### Changed Files");
                foreach (var file in codeChanges.FileChanges.Take(_settings.MaxFilesToAnalyze))
                {
                    sb.AppendLine($"- [{file.ChangeType}] {file.Path} (+{file.LinesAdded}/-{file.LinesDeleted})");
                }
            }
        }

        sb.AppendLine();
        sb.AppendLine("## Required Output Format");
        sb.AppendLine("Respond with a JSON object containing:");
        sb.AppendLine("```json");
        sb.AppendLine("{");
        sb.AppendLine("  \"summary\": \"Brief 1-2 sentence summary of what this PR does\",");
        sb.AppendLine("  \"description\": \"Detailed paragraph describing the changes\",");
        sb.AppendLine("  \"keyChanges\": [\"Change 1\", \"Change 2\", \"Change 3\"],");
        sb.AppendLine("  \"changeType\": \"Feature|BugFix|Refactoring|Documentation|Performance|Security|Dependency\",");
        sb.AppendLine("  \"hasBreakingChanges\": false,");
        sb.AppendLine("  \"breakingChangesDescription\": \"Description if hasBreakingChanges is true\",");
        sb.AppendLine("  \"technicalNotes\": \"Any technical implementation notes\"");
        sb.AppendLine("}");
        sb.AppendLine("```");

        return sb.ToString();
    }

    private async Task<string?> CallAIServiceAsync(string prompt, CancellationToken cancellationToken)
    {
        var requestBody = new
        {
            messages = new[]
            {
                new { role = "system", content = GetSystemPrompt() },
                new { role = "user", content = prompt }
            },
            max_tokens = _settings.MaxTokens,
            temperature = _settings.Temperature
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Build the request URL based on provider
        var requestUri = _settings.Provider switch
        {
            AIProvider.AzureOpenAI => $"{_settings.Endpoint.TrimEnd('/')}/openai/deployments/{_settings.ModelDeployment}/chat/completions?api-version=2024-02-15-preview",
            AIProvider.OpenAI => "https://api.openai.com/v1/chat/completions",
            AIProvider.GitHubModels => "https://models.inference.ai.azure.com/chat/completions",
            _ => throw new NotSupportedException($"AI provider {_settings.Provider} is not supported")
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
        request.Content = content;

        // Set authentication header based on provider
        if (_settings.Provider == AIProvider.AzureOpenAI)
        {
            request.Headers.Add("api-key", _settings.ApiKey);
        }
        else
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
        }

        _logger.LogDebug("Calling AI service at {Endpoint}", requestUri);

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(TimeSpan.FromSeconds(_settings.TimeoutSeconds));

        var response = await _httpClient.SendAsync(request, cts.Token);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("AI service returned {StatusCode}: {Error}", response.StatusCode, errorContent);
            return null;
        }

        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        
        // Parse the response to extract the content
        using var doc = JsonDocument.Parse(responseJson);
        var choices = doc.RootElement.GetProperty("choices");
        if (choices.GetArrayLength() > 0)
        {
            var message = choices[0].GetProperty("message");
            return message.GetProperty("content").GetString();
        }

        return null;
    }

    private AIGeneratedContent? ParseAIResponse(string response)
    {
        try
        {
            // Try to extract JSON from the response
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}');
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonContent = response.Substring(jsonStart, jsonEnd - jsonStart + 1);
                
                using var doc = JsonDocument.Parse(jsonContent);
                var root = doc.RootElement;

                var keyChanges = new List<string>();
                if (root.TryGetProperty("keyChanges", out var keyChangesElement))
                {
                    foreach (var change in keyChangesElement.EnumerateArray())
                    {
                        var changeStr = change.GetString();
                        if (!string.IsNullOrEmpty(changeStr))
                        {
                            keyChanges.Add(changeStr);
                        }
                    }
                }

                return new AIGeneratedContent
                {
                    Summary = root.TryGetProperty("summary", out var summary) 
                        ? summary.GetString() ?? "No summary available" 
                        : "No summary available",
                    Description = root.TryGetProperty("description", out var desc) 
                        ? desc.GetString() ?? "No description available" 
                        : "No description available",
                    KeyChanges = keyChanges,
                    ChangeType = root.TryGetProperty("changeType", out var changeType) 
                        ? changeType.GetString() ?? "Feature" 
                        : "Feature",
                    HasBreakingChanges = root.TryGetProperty("hasBreakingChanges", out var breaking) 
                        && breaking.GetBoolean(),
                    BreakingChangesDescription = root.TryGetProperty("breakingChangesDescription", out var breakingDesc) 
                        ? breakingDesc.GetString() 
                        : null,
                    TechnicalNotes = root.TryGetProperty("technicalNotes", out var techNotes) 
                        ? techNotes.GetString() 
                        : null
                };
            }
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to parse AI response as JSON, using raw response");
        }

        // Fallback: create a simple response from the raw text
        return new AIGeneratedContent
        {
            Summary = response.Length > 200 ? response[..200] + "..." : response,
            Description = response,
            KeyChanges = [],
            ChangeType = "Feature",
            HasBreakingChanges = false
        };
    }

    private string GetSystemPrompt()
    {
        var style = _settings.ContentStyle switch
        {
            ContentStyle.Casual => "Use a friendly, conversational tone.",
            ContentStyle.Technical => "Use precise technical language with implementation details.",
            _ => "Use a professional, clear tone suitable for documentation."
        };

        return $"""
            You are a technical documentation assistant that analyzes code changes and generates clear, 
            concise wiki content. {style}
            
            Always respond with valid JSON in the exact format requested.
            Focus on what changed, why it matters, and any important technical details.
            Be specific about the changes - avoid vague descriptions.
            If there are breaking changes, clearly identify them.
            """;
    }
}
