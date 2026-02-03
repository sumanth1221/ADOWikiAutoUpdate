# Contributing to ADO Wiki Auto Update

Thank you for your interest in contributing to ADO Wiki Auto Update! This document provides guidelines for contributing to the project.

## Code of Conduct

Please be respectful and constructive in all interactions.

## How to Contribute

### Reporting Issues

1. Check if the issue already exists
2. Create a new issue with a clear title and description
3. Include steps to reproduce, expected behavior, and actual behavior
4. Add relevant labels (bug, enhancement, documentation, etc.)

### Submitting Pull Requests

1. **Fork the repository** and create a new branch from `main`
2. **Follow naming conventions:**
   - Feature branches: `feature/{feature-name}`
   - Bug fixes: `fix/{bug-description}`
   - Documentation: `docs/{doc-topic}`
3. **Write clean code:**
   - Follow C# coding conventions
   - Add XML documentation for public APIs
   - Keep methods small and focused
4. **Add tests:**
   - Write unit tests for new functionality
   - Ensure all existing tests pass
5. **Update documentation** if needed
6. **Submit a pull request** with a clear description

### Development Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/ADOWikiAutoUpdate.git
   cd ADOWikiAutoUpdate
   ```

2. Install prerequisites:
   - .NET 8.0 SDK
   - Azure Functions Core Tools v4
   - VS Code or Visual Studio 2022

3. Copy the template configuration:
   ```bash
   cp src/ADOWikiAutoUpdate.Functions/local.settings.json.template src/ADOWikiAutoUpdate.Functions/local.settings.json
   ```

4. Update configuration values in `local.settings.json`

5. Build and test:
   ```bash
   dotnet build
   dotnet test
   ```

6. Run locally:
   ```bash
   cd src/ADOWikiAutoUpdate.Functions
   func start
   ```

### Code Style

- Use C# naming conventions (PascalCase for public members, camelCase for local variables)
- Use `var` when the type is obvious
- Prefer async/await for asynchronous operations
- Add null checks for parameters
- Use meaningful variable and method names
- Keep lines under 120 characters

### Commit Messages

Use clear, descriptive commit messages:
- `feat: Add support for custom templates`
- `fix: Handle null PR description`
- `docs: Update configuration guide`
- `test: Add tests for AI content generation`
- `refactor: Extract wiki service interface`

### Testing

- Write unit tests for all new functionality
- Use descriptive test names that explain the scenario
- Mock external dependencies (Azure DevOps API, Azure OpenAI)
- Aim for high code coverage

### Pull Request Checklist

- [ ] Code follows project style guidelines
- [ ] Tests added/updated and passing
- [ ] Documentation updated if needed
- [ ] No sensitive data (secrets, tokens) in code
- [ ] Commit messages are clear and descriptive
- [ ] Branch is up to date with `main`

## Questions?

If you have questions, feel free to open an issue for discussion.

Thank you for contributing! 🎉
