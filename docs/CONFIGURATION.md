# ADO Wiki Auto Update - Configuration

## Environment Variables / App Settings

This document describes all configuration settings available for the ADO Wiki Auto Update service.

## Quick Setup

Copy the following JSON and update the values marked with `YOUR_`:

```json
{
  "AzureDevOps__OrganizationUrl": "https://dev.azure.com/YOUR_ORGANIZATION",
  "AzureDevOps__PersonalAccessToken": "YOUR_PAT_TOKEN",
  "Wiki__WikiName": "YOUR_WIKI_NAME",
  "Wiki__WikiProject": "YOUR_PROJECT",
  "Wiki__BasePath": "/Release-Notes",
  "Webhook__AllowedTargetBranches__0": "refs/heads/main",
  "Webhook__AllowedTargetBranches__1": "refs/heads/master"
}
```

## Full Configuration

### Azure DevOps Connection

```json
{
  "AzureDevOps__OrganizationUrl": "https://dev.azure.com/myorg",
  "AzureDevOps__PersonalAccessToken": "xxxxx",
  "AzureDevOps__DefaultProject": "MyProject",
  "AzureDevOps__TimeoutSeconds": "30",
  "AzureDevOps__UseManagedIdentity": "false"
}
```

### Wiki Configuration

```json
{
  "Wiki__WikiName": "MyProject.wiki",
  "Wiki__WikiProject": "MyProject",
  "Wiki__BasePath": "/Release-Notes",
  "Wiki__PageNamingPattern": "{Year}/{Month}/{Repository}",
  "Wiki__GroupByDate": "true",
  "Wiki__IncludeWorkItems": "true",
  "Wiki__IncludeReviewers": "true",
  "Wiki__IncludeDescription": "true",
  "Wiki__IncludeLabels": "true",
  "Wiki__MaxDescriptionLength": "500",
  "Wiki__DateFormat": "yyyy-MM-dd HH:mm",
  "Wiki__NewestFirst": "true",
  "Wiki__CustomTemplate": null
}
```

### Webhook Settings

```json
{
  "Webhook__SharedSecret": "",
  "Webhook__ValidateSignature": "true",
  "Webhook__MaxPayloadSizeBytes": "1048576",
  "Webhook__OnlyCompletedPullRequests": "true",
  "Webhook__AllowedTargetBranches__0": "refs/heads/main",
  "Webhook__AllowedTargetBranches__1": "refs/heads/master",
  "Webhook__IncludedRepositories__0": "",
  "Webhook__ExcludedRepositories__0": "",
  "Webhook__RequiredLabels__0": "",
  "Webhook__ExcludedLabels__0": "no-wiki",
  "Webhook__ExcludedLabels__1": "skip-release-notes"
}
```

### Resilience Settings

```json
{
  "Resilience__MaxRetryAttempts": "3",
  "Resilience__RetryDelayMilliseconds": "1000",
  "Resilience__UseExponentialBackoff": "true",
  "Resilience__MaxRetryDelayMilliseconds": "30000",
  "Resilience__CircuitBreakerFailureThreshold": "5",
  "Resilience__CircuitBreakerSamplingDurationSeconds": "30",
  "Resilience__CircuitBreakerBreakDurationSeconds": "30",
  "Resilience__TimeoutSeconds": "30"
}
```

## PAT Token Scopes Required

Your Personal Access Token needs the following scopes:

| Scope | Permission | Purpose |
|-------|------------|---------|
| Code | Read | Read PR details and commits |
| Wiki | Read & Write | Read and update wiki pages |
| Work Items | Read | Read linked work items |

## Examples

### Example 1: Basic Setup

Only update wiki for main branch merges:

```json
{
  "AzureDevOps__OrganizationUrl": "https://dev.azure.com/contoso",
  "AzureDevOps__PersonalAccessToken": "xxxxx",
  "Wiki__WikiName": "ContosoDocs",
  "Wiki__WikiProject": "ContosoApp",
  "Wiki__BasePath": "/Releases",
  "Webhook__AllowedTargetBranches__0": "refs/heads/main"
}
```

### Example 2: Multiple Repositories

Only include specific repositories:

```json
{
  "Webhook__IncludedRepositories__0": "Backend",
  "Webhook__IncludedRepositories__1": "Frontend",
  "Webhook__IncludedRepositories__2": "API"
}
```

### Example 3: Label-Based Filtering

Only create wiki entries for PRs with "release-notes" label:

```json
{
  "Webhook__RequiredLabels__0": "release-notes"
}
```

### Example 4: Custom Wiki Structure

Organize by repository, then year, then month:

```json
{
  "Wiki__BasePath": "/Release-Notes",
  "Wiki__PageNamingPattern": "{Repository}/{Year}/{Month}"
}
```

This creates pages like:
- `/Release-Notes/Backend/2026/01`
- `/Release-Notes/Frontend/2026/02`

### Example 5: Custom Template

```json
{
  "Wiki__CustomTemplate": "## PR #{PullRequestId}: {Title}\\n\\n**Merged by:** {Author}\\n**Date:** {Date}\\n\\n{Description}\\n\\n---"
}
```

## Production Recommendations

1. **Use Key Vault for secrets**
   ```
   AzureDevOps__PersonalAccessToken=@Microsoft.KeyVault(SecretUri=https://mykv.vault.azure.net/secrets/AzureDevOpsPAT/)
   ```

2. **Enable signature validation**
   ```json
   {
     "Webhook__ValidateSignature": "true",
     "Webhook__SharedSecret": "@Microsoft.KeyVault(SecretUri=...)"
   }
   ```

3. **Configure Application Insights**
   ```
   APPLICATIONINSIGHTS_CONNECTION_STRING=InstrumentationKey=xxx;IngestionEndpoint=...
   ```

4. **Set appropriate timeouts**
   ```json
   {
     "AzureDevOps__TimeoutSeconds": "30",
     "Resilience__TimeoutSeconds": "30"
   }
   ```
