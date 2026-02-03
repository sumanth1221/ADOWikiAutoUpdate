# Security Policy

## Supported Versions

| Version | Supported          |
| ------- | ------------------ |
| 1.x     | :white_check_mark: |

## Reporting a Vulnerability

If you discover a security vulnerability, please follow these steps:

1. **Do NOT** create a public GitHub issue
2. Send a private report describing the vulnerability
3. Include steps to reproduce if possible
4. Allow reasonable time for a fix before public disclosure

## Security Best Practices

When deploying this solution, follow these security practices:

### Secrets Management

- **Never commit secrets** to source control
- Use **Azure Key Vault** for production secrets
- Use **managed identity** when possible
- Rotate PAT tokens regularly

### Azure DevOps PAT Scopes

Use minimum required scopes:
- `Code (Read)` - Read PR details and diffs
- `Wiki (Read & Write)` - Update wiki pages
- `Work Items (Read)` - Read linked work items

### Function App Security

- Enable **function-level authorization** (`AuthorizationLevel.Function`)
- Use **HTTPS only**
- Enable **managed identity** for Key Vault access
- Configure **IP restrictions** if possible
- Enable **Application Insights** for monitoring

### Webhook Security

- Configure a **shared secret** for webhook signature validation
- Set `Webhook__ValidateSignature` to `true` in production
- Use **HTTPS** webhook URLs only

### Network Security

- Deploy in a **Virtual Network** for additional isolation
- Use **Private Endpoints** for Azure services
- Configure **firewall rules** on storage accounts

## Configuration Files

Files that should **NEVER** be committed:
- `local.settings.json` (contains secrets)
- Any file with actual API keys or tokens

Files that are safe to commit:
- `local.settings.json.template` (placeholder values only)
- `local.settings.production.json.template` (Key Vault references)
