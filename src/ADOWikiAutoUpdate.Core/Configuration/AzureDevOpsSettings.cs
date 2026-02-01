using System.ComponentModel.DataAnnotations;

namespace ADOWikiAutoUpdate.Core.Configuration;

/// <summary>
/// Configuration settings for Azure DevOps connection.
/// </summary>
public sealed class AzureDevOpsSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "AzureDevOps";

    /// <summary>
    /// The Azure DevOps organization URL (e.g., https://dev.azure.com/myorg).
    /// </summary>
    [Required(ErrorMessage = "Azure DevOps Organization URL is required")]
    [Url(ErrorMessage = "Invalid URL format for Organization URL")]
    public string OrganizationUrl { get; set; } = string.Empty;

    /// <summary>
    /// Personal Access Token for authentication.
    /// Required scopes: Code (Read), Wiki (Read & Write), Work Items (Read)
    /// </summary>
    [Required(ErrorMessage = "Personal Access Token is required")]
    public string PersonalAccessToken { get; set; } = string.Empty;

    /// <summary>
    /// The default project name to use if not specified in webhook.
    /// </summary>
    public string? DefaultProject { get; set; }

    /// <summary>
    /// Connection timeout in seconds.
    /// </summary>
    [Range(5, 300, ErrorMessage = "Timeout must be between 5 and 300 seconds")]
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Whether to use managed identity for authentication (alternative to PAT).
    /// </summary>
    public bool UseManagedIdentity { get; set; } = false;
}
