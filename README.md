# ADO Wiki Auto Update

An enterprise-grade Azure Function that automatically updates your Azure DevOps Wiki when Pull Requests are completed to specified branches (e.g., main/master).

## Features

- 🚀 **Automatic Wiki Updates**: Automatically generates release notes in your ADO Wiki when PRs are merged
- 🤖 **AI-Powered Content**: Uses Azure OpenAI (GPT-4) to generate professional, detailed release notes
- 🔒 **Secure**: Webhook signature validation, function-level authorization, Key Vault integration
- ⚡ **Resilient**: Built-in retry policies, circuit breakers, and timeouts
- 📝 **Customizable**: Flexible templates, configurable content options, skip patterns
- 🏗️ **Enterprise-Ready**: Clean architecture, comprehensive logging, Application Insights telemetry
- 🎯 **Smart Filtering**: Skip wiki updates using PR title patterns like `[skip-wiki]` or `[no-wiki]`

## Architecture

```
┌─────────────────┐     ┌──────────────────┐     ┌─────────────────┐     ┌─────────────────┐
│   Azure DevOps  │────▶│  Azure Function  │────▶│   Azure OpenAI  │────▶│   ADO Wiki      │
│   (Webhook)     │     │  (This Service)  │     │   (GPT-4)       │     │   (Updated)     │
└─────────────────┘     └──────────────────┘     └─────────────────┘     └─────────────────┘
```

### How It Works

1. **PR Completed**: A pull request is merged to main/master
2. **Webhook Triggered**: Azure DevOps sends a webhook to the Function App
3. **PR Analysis**: Function retrieves PR details, diff, and linked work items
4. **AI Processing**: Azure OpenAI generates professional release notes from the changes
5. **Wiki Updated**: Release notes are added to the Azure DevOps Wiki

## Quick Start

### Prerequisites

- .NET 8.0 SDK
- Azure Functions Core Tools v4
- Azure DevOps organization with Wiki enabled
- Azure OpenAI resource with GPT-4 deployment
- Personal Access Token (PAT) with scopes:
  - `Code (Read)` - To read PR details and diffs
  - `Wiki (Read & Write)` - To update wiki pages
  - `Work Items (Read)` - To read linked work items

### Configuration

1. **Copy the template configuration:**
   ```bash
   cp src/ADOWikiAutoUpdate.Functions/local.settings.json.template src/ADOWikiAutoUpdate.Functions/local.settings.json
   ```

2. **Update the configuration values:**

   | Setting | Description |
   |---------|-------------|
   | `AzureDevOps__OrganizationUrl` | Your Azure DevOps organization URL (e.g., `https://dev.azure.com/myorg`) |
   | `AzureDevOps__PersonalAccessToken` | Your PAT token with required scopes |
   | `Wiki__WikiName` | Name of your wiki (usually same as project name for project wikis) |
   | `Wiki__WikiProject` | Project containing the wiki |
   | `Wiki__BasePath` | Base path for release notes (e.g., `/Release-Notes`) |
   | `AI__Endpoint` | Azure OpenAI endpoint URL |
   | `AI__ApiKey` | Azure OpenAI API key |
   | `AI__ModelDeployment` | Model deployment name (e.g., `gpt-4o`) |

### Running Locally

```bash
cd src/ADOWikiAutoUpdate.Functions
func start
```

The function will be available at: `http://localhost:7071/api/webhooks/pullrequest`

### Testing the Webhook

Send a test POST request:

```bash
curl -X POST http://localhost:7071/api/webhooks/pullrequest \
  -H "Content-Type: application/json" \
  -d @sample-webhook-payload.json
```

## Configuration Reference

### AzureDevOps Settings

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| `OrganizationUrl` | string | Required | Azure DevOps organization URL |
| `PersonalAccessToken` | string | Required | PAT for authentication |
| `DefaultProject` | string | null | Default project name |
| `TimeoutSeconds` | int | 30 | API request timeout |
| `UseManagedIdentity` | bool | false | Use managed identity instead of PAT |

### Wiki Settings

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| `WikiName` | string | Required | Wiki name/identifier |
| `WikiProject` | string | Required | Project containing the wiki |
| `BasePath` | string | `/Release-Notes` | Base path for wiki pages |
| `PageNamingPattern` | string | `{Year}/{Month}/{Repository}` | Page naming pattern |
| `GroupByDate` | bool | true | Group entries by date |
| `IncludeWorkItems` | bool | true | Include linked work items |
| `IncludeReviewers` | bool | true | Include reviewer information |
| `IncludeDescription` | bool | true | Include PR description |
| `IncludeLabels` | bool | true | Include PR labels |
| `MaxDescriptionLength` | int | 500 | Max description length (0 = unlimited) |
| `DateFormat` | string | `yyyy-MM-dd HH:mm` | Date format for display |
| `NewestFirst` | bool | true | Add new entries at top |
| `CustomTemplate` | string | null | Custom markdown template |

### Page Naming Pattern Placeholders

| Placeholder | Description | Example |
|-------------|-------------|---------|
| `{Year}` | 4-digit year | 2026 |
| `{Month}` | 2-digit month | 01 |
| `{Day}` | 2-digit day | 15 |
| `{Repository}` | Repository name | MyRepo |
| `{Branch}` | Target branch name | main |
| `{Date}` | Full date | 2026-01-15 |
| `{Project}` | Project name | MyProject |

### Webhook Settings

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| `SharedSecret` | string | null | Webhook signature secret |
| `ValidateSignature` | bool | true | Enable signature validation |
| `MaxPayloadSizeBytes` | int | 1048576 | Max payload size (1MB) |
| `OnlyCompletedPullRequests` | bool | true | Only process completed PRs |
| `AllowedTargetBranches` | string[] | `[main, master]` | Branches to trigger on |
| `IncludedRepositories` | string[] | [] | Repos to include (empty = all) |
| `ExcludedRepositories` | string[] | [] | Repos to exclude |
| `RequiredLabels` | string[] | [] | Required labels to trigger |
| `ExcludedLabels` | string[] | `[no-wiki, skip-release-notes]` | Labels that skip wiki update |
| `SkipTitlePatterns` | string[] | `[[skip-wiki], [no-wiki]]` | PR title patterns that skip wiki update |

### AI Settings

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| `Enabled` | bool | true | Enable AI-powered content generation |
| `Provider` | string | `AzureOpenAI` | AI provider (AzureOpenAI) |
| `Endpoint` | string | Required | Azure OpenAI endpoint URL |
| `ApiKey` | string | Required | Azure OpenAI API key |
| `ModelDeployment` | string | `gpt-4o` | Model deployment name |
| `MaxTokens` | int | 1000 | Maximum tokens for response |
| `Temperature` | double | 0.3 | Creativity level (0-1) |
| `MaxDiffSize` | int | 30000 | Maximum diff size to analyze |
| `MaxFilesToAnalyze` | int | 20 | Maximum files to include in analysis |
| `TimeoutSeconds` | int | 60 | AI request timeout |
| `IncludeTechnicalDetails` | bool | true | Include technical details in notes |
| `DetectBreakingChanges` | bool | true | Detect and highlight breaking changes |
| `ContentStyle` | string | `Professional` | Writing style for content |
| `FallbackBehavior` | string | `UseBasicTemplate` | Behavior when AI fails |

### Resilience Settings

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| `MaxRetryAttempts` | int | 3 | Maximum retry attempts |
| `RetryDelayMilliseconds` | int | 1000 | Initial retry delay |
| `UseExponentialBackoff` | bool | true | Use exponential backoff |
| `MaxRetryDelayMilliseconds` | int | 30000 | Maximum retry delay |
| `CircuitBreakerFailureThreshold` | int | 5 | Circuit breaker threshold |
| `CircuitBreakerSamplingDurationSeconds` | int | 30 | Sampling window |
| `CircuitBreakerBreakDurationSeconds` | int | 30 | Break duration |
| `TimeoutSeconds` | int | 30 | Request timeout |

## Skipping Wiki Updates

You can skip wiki updates for specific PRs using:

### PR Title Patterns
Add any of these patterns to your PR title:
- `[skip-wiki]` - e.g., `[skip-wiki] Fix minor typo`
- `[no-wiki]` - e.g., `Update README [no-wiki]`

### PR Labels
Add any of these labels to your PR:
- `no-wiki`
- `skip-release-notes`

## Custom Templates

You can provide a custom template using the `Wiki__CustomTemplate` setting:

```
## {Title}

**Author:** {Author}
**Merged:** {Date}

### Description
{Description}

### Work Items
{WorkItems}

### Reviewers
{Reviewers}

### Labels
{Labels}

[View PR]({Url})

---
```

### Available Placeholders

| Placeholder | Description |
|-------------|-------------|
| `{Title}` | PR title |
| `{Author}` | PR author |
| `{Date}` | Completion date |
| `{Description}` | PR description |
| `{Url}` | Link to PR |
| `{PullRequestId}` | PR ID |
| `{Repository}` | Repository name |
| `{SourceBranch}` | Source branch |
| `{TargetBranch}` | Target branch |
| `{MergeCommit}` | Merge commit ID |
| `{WorkItems}` | Linked work items list |
| `{Reviewers}` | Reviewer names |
| `{Labels}` | PR labels |

## Setting Up Azure DevOps Webhook

1. Go to **Project Settings** > **Service Hooks**
2. Click **Create subscription**
3. Select **Web Hooks**
4. Choose event: **Pull request merged**
5. Configure filters:
   - Repository: (your repository or any)
   - Target branch: `refs/heads/main` (or your target branches)
6. Set URL: `https://your-function-app.azurewebsites.net/api/webhooks/pullrequest?code=YOUR_FUNCTION_KEY`
7. (Optional) Set shared secret for signature validation

## Deployment to Azure

### Using Azure CLI

```bash
# Create resource group
az group create --name rg-ado-wiki-update --location eastus

# Create storage account
az storage account create \
  --name stadowikiupdate \
  --resource-group rg-ado-wiki-update \
  --sku Standard_LRS

# Create function app
az functionapp create \
  --name func-ado-wiki-update \
  --resource-group rg-ado-wiki-update \
  --storage-account stadowikiupdate \
  --consumption-plan-location eastus \
  --runtime dotnet-isolated \
  --runtime-version 8 \
  --functions-version 4

# Deploy
func azure functionapp publish func-ado-wiki-update
```

### Using Azure Key Vault for Secrets

For production, store secrets in Key Vault:

```bash
# Create Key Vault
az keyvault create \
  --name kv-ado-wiki-update \
  --resource-group rg-ado-wiki-update

# Add secrets
az keyvault secret set --vault-name kv-ado-wiki-update --name AzureDevOpsPAT --value "your-pat"
az keyvault secret set --vault-name kv-ado-wiki-update --name WebhookSecret --value "your-secret"
az keyvault secret set --vault-name kv-ado-wiki-update --name OpenAIApiKey --value "your-openai-key"

# Enable managed identity
az functionapp identity assign --name func-ado-wiki-update --resource-group rg-ado-wiki-update

# Grant Key Vault access
az keyvault set-policy --name kv-ado-wiki-update \
  --object-id <function-app-principal-id> \
  --secret-permissions get list
```

Update app settings to use Key Vault references:
```
AzureDevOps__PersonalAccessToken=@Microsoft.KeyVault(SecretUri=https://kv-ado-wiki-update.vault.azure.net/secrets/AzureDevOpsPAT/)
AI__ApiKey=@Microsoft.KeyVault(SecretUri=https://kv-ado-wiki-update.vault.azure.net/secrets/OpenAIApiKey/)
```

## Monitoring

### Health Check

```bash
curl https://your-function-app.azurewebsites.net/api/health
```

### Application Insights

The function automatically sends telemetry to Application Insights. Configure the connection string:

```
APPLICATIONINSIGHTS_CONNECTION_STRING=InstrumentationKey=...
```

## Troubleshooting

### Common Issues

| Issue | Solution |
|-------|----------|
| 401 Unauthorized | Check PAT token and scopes |
| 404 Wiki not found | Verify wiki name and project |
| Webhook not triggering | Check target branch configuration |
| Labels not showing | Ensure labels are marked as "active" |

### Logs

View logs in Application Insights or locally:

```bash
func start --verbose
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Run tests: `dotnet test`
4. Submit a pull request

## License

MIT License - see LICENSE file for details. 
