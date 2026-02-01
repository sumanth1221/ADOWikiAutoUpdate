using System.Text;
using System.Text.RegularExpressions;
using ADOWikiAutoUpdate.Core.Configuration;
using ADOWikiAutoUpdate.Core.Interfaces;
using ADOWikiAutoUpdate.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ADOWikiAutoUpdate.Core.Services;

/// <summary>
/// Generates wiki content from pull request data.
/// </summary>
public sealed partial class WikiContentGenerator : IWikiContentGenerator
{
    private readonly WikiSettings _settings;
    private readonly ILogger<WikiContentGenerator> _logger;

    public WikiContentGenerator(
        IOptions<WikiSettings> settings,
        ILogger<WikiContentGenerator> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public string GenerateContent(PullRequest pullRequest)
    {
        _logger.LogDebug("Generating wiki content for PR #{PullRequestId}", pullRequest.Id);

        if (!string.IsNullOrWhiteSpace(_settings.CustomTemplate))
        {
            return ApplyCustomTemplate(pullRequest);
        }

        return GenerateDefaultContent(pullRequest);
    }

    /// <inheritdoc />
    public string GeneratePagePath(PullRequest pullRequest)
    {
        var completedDate = pullRequest.CompletedDate ?? DateTimeOffset.UtcNow;
        
        var path = _settings.PageNamingPattern
            .Replace("{Year}", completedDate.Year.ToString())
            .Replace("{Month}", completedDate.Month.ToString("D2"))
            .Replace("{Day}", completedDate.Day.ToString("D2"))
            .Replace("{Repository}", SanitizeForPath(pullRequest.RepositoryName))
            .Replace("{Branch}", SanitizeForPath(ExtractBranchName(pullRequest.TargetBranch)))
            .Replace("{Date}", completedDate.ToString("yyyy-MM-dd"))
            .Replace("{Project}", SanitizeForPath(pullRequest.ProjectName));

        var fullPath = $"{_settings.BasePath.TrimEnd('/')}/{path.TrimStart('/')}";
        
        _logger.LogDebug("Generated wiki path: {WikiPath}", fullPath);
        return fullPath;
    }

    /// <inheritdoc />
    public string MergeContent(string? existingContent, string newContent, string? sectionHeader, bool addAtTop)
    {
        var builder = new StringBuilder();

        if (string.IsNullOrWhiteSpace(existingContent))
        {
            // New page - add page header and content
            if (!string.IsNullOrWhiteSpace(sectionHeader))
            {
                builder.AppendLine($"# {sectionHeader}");
                builder.AppendLine();
            }
            builder.Append(newContent);
            return builder.ToString();
        }

        // Check if this PR is already in the content (avoid duplicates)
        // Look for the PR title pattern in the new content and check if it exists
        var prTitleMatch = ExtractPrTitleFromContent(newContent);
        if (!string.IsNullOrEmpty(prTitleMatch) && existingContent.Contains(prTitleMatch))
        {
            _logger.LogInformation("PR entry already exists in wiki page, skipping duplicate");
            return existingContent;
        }

        if (addAtTop)
        {
            // Find the page header and insert new content right after it
            var lines = existingContent.Split('\n');
            var insertedContent = false;

            foreach (var line in lines)
            {
                builder.AppendLine(line);
                
                // Insert after the main page header (# Title)
                if (!insertedContent && line.StartsWith("# "))
                {
                    builder.AppendLine();
                    builder.Append(newContent);
                    insertedContent = true;
                }
            }

            // If no header found, just prepend the content
            if (!insertedContent)
            {
                return newContent + Environment.NewLine + existingContent;
            }
        }
        else
        {
            // Add at the bottom
            builder.Append(existingContent.TrimEnd());
            builder.AppendLine();
            builder.AppendLine();
            builder.Append(newContent);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Extracts the PR title pattern from generated content to check for duplicates.
    /// </summary>
    private static string? ExtractPrTitleFromContent(string content)
    {
        // Look for pattern: ### [Title](url) or | **PR** | [#123]
        var titleMatch = Regex.Match(content, @"### \[(.+?)\]\(");
        if (titleMatch.Success)
        {
            return $"### [{titleMatch.Groups[1].Value}]";
        }

        var prMatch = Regex.Match(content, @"\| \*\*PR\*\* \| \[#(\d+)\]");
        if (prMatch.Success)
        {
            return $"[#{prMatch.Groups[1].Value}]";
        }

        return null;
    }

    private string GenerateDefaultContent(PullRequest pullRequest)
    {
        var builder = new StringBuilder();
        var completedDate = pullRequest.CompletedDate ?? DateTimeOffset.UtcNow;

        // Entry header with date if grouping by date
        if (_settings.GroupByDate)
        {
            builder.AppendLine($"## {completedDate.ToString(_settings.DateFormat)}");
            builder.AppendLine();
        }

        // PR Title with link
        builder.AppendLine($"### [{pullRequest.Title}]({pullRequest.Url})");
        builder.AppendLine();

        // Metadata table
        builder.AppendLine("| Property | Value |");
        builder.AppendLine("|----------|-------|");
        builder.AppendLine($"| **PR** | [#{pullRequest.Id}]({pullRequest.Url}) |");
        builder.AppendLine($"| **Author** | {pullRequest.Author} |");
        builder.AppendLine($"| **Repository** | {pullRequest.RepositoryName} |");
        builder.AppendLine($"| **Branch** | `{ExtractBranchName(pullRequest.SourceBranch)}` → `{ExtractBranchName(pullRequest.TargetBranch)}` |");
        builder.AppendLine($"| **Merged** | {completedDate.ToString(_settings.DateFormat)} |");

        if (!string.IsNullOrEmpty(pullRequest.MergeCommitId))
        {
            builder.AppendLine($"| **Commit** | `{pullRequest.MergeCommitId[..Math.Min(8, pullRequest.MergeCommitId.Length)]}` |");
        }

        builder.AppendLine();

        // Description
        if (_settings.IncludeDescription && !string.IsNullOrWhiteSpace(pullRequest.Description))
        {
            builder.AppendLine("#### Description");
            builder.AppendLine();
            
            var description = pullRequest.Description;
            if (_settings.MaxDescriptionLength > 0 && description.Length > _settings.MaxDescriptionLength)
            {
                description = description[.._settings.MaxDescriptionLength] + "...";
            }
            
            builder.AppendLine(description);
            builder.AppendLine();
        }

        // Labels
        if (_settings.IncludeLabels && pullRequest.Labels.Count > 0)
        {
            builder.AppendLine("#### Labels");
            builder.AppendLine();
            builder.AppendLine(string.Join(" ", pullRequest.Labels.Select(l => $"`{l}`")));
            builder.AppendLine();
        }

        // Work Items
        if (_settings.IncludeWorkItems && pullRequest.LinkedWorkItems.Count > 0)
        {
            builder.AppendLine("#### Linked Work Items");
            builder.AppendLine();
            
            foreach (var workItem in pullRequest.LinkedWorkItems)
            {
                var icon = GetWorkItemIcon(workItem.Type);
                builder.AppendLine($"- {icon} [{workItem.Type} #{workItem.Id}]({workItem.Url}): {workItem.Title}");
            }
            
            builder.AppendLine();
        }

        // Reviewers
        if (_settings.IncludeReviewers && pullRequest.Reviewers.Count > 0)
        {
            builder.AppendLine("#### Reviewers");
            builder.AppendLine();
            
            foreach (var reviewer in pullRequest.Reviewers.Where(r => r.Vote > 0))
            {
                var voteIcon = reviewer.Vote >= 10 ? "✅" : "👍";
                var required = reviewer.IsRequired ? " (Required)" : "";
                builder.AppendLine($"- {voteIcon} {reviewer.DisplayName}{required}");
            }
            
            builder.AppendLine();
        }

        builder.AppendLine("---");
        builder.AppendLine();

        return builder.ToString();
    }

    private string ApplyCustomTemplate(PullRequest pullRequest)
    {
        var completedDate = pullRequest.CompletedDate ?? DateTimeOffset.UtcNow;

        var content = _settings.CustomTemplate!
            .Replace("{Title}", pullRequest.Title)
            .Replace("{Author}", pullRequest.Author)
            .Replace("{Date}", completedDate.ToString(_settings.DateFormat))
            .Replace("{Description}", pullRequest.Description ?? "")
            .Replace("{Url}", pullRequest.Url)
            .Replace("{PullRequestId}", pullRequest.Id.ToString())
            .Replace("{Repository}", pullRequest.RepositoryName)
            .Replace("{SourceBranch}", ExtractBranchName(pullRequest.SourceBranch))
            .Replace("{TargetBranch}", ExtractBranchName(pullRequest.TargetBranch))
            .Replace("{MergeCommit}", pullRequest.MergeCommitId ?? "");

        // Work items placeholder
        if (content.Contains("{WorkItems}"))
        {
            var workItems = pullRequest.LinkedWorkItems.Count > 0
                ? string.Join("\n", pullRequest.LinkedWorkItems.Select(wi => $"- [{wi.Type} #{wi.Id}]({wi.Url}): {wi.Title}"))
                : "_No linked work items_";
            content = content.Replace("{WorkItems}", workItems);
        }

        // Reviewers placeholder
        if (content.Contains("{Reviewers}"))
        {
            var reviewers = pullRequest.Reviewers.Count > 0
                ? string.Join(", ", pullRequest.Reviewers.Where(r => r.Vote > 0).Select(r => r.DisplayName))
                : "_No reviewers_";
            content = content.Replace("{Reviewers}", reviewers);
        }

        // Labels placeholder
        if (content.Contains("{Labels}"))
        {
            var labels = pullRequest.Labels.Count > 0
                ? string.Join(" ", pullRequest.Labels.Select(l => $"`{l}`"))
                : "_No labels_";
            content = content.Replace("{Labels}", labels);
        }

        return content;
    }

    private static string ExtractBranchName(string refName)
    {
        // Remove refs/heads/ prefix if present
        const string prefix = "refs/heads/";
        return refName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            ? refName[prefix.Length..]
            : refName;
    }

    private static string SanitizeForPath(string value)
    {
        // Replace invalid path characters
        return InvalidPathCharsRegex().Replace(value, "-");
    }

    private static string GetWorkItemIcon(string workItemType)
    {
        return workItemType.ToLowerInvariant() switch
        {
            "bug" => "🐛",
            "user story" => "📖",
            "feature" => "✨",
            "task" => "📋",
            "epic" => "🏔️",
            "issue" => "❗",
            _ => "📌"
        };
    }

    [GeneratedRegex(@"[<>:""/\\|?*\s]")]
    private static partial Regex InvalidPathCharsRegex();
}
