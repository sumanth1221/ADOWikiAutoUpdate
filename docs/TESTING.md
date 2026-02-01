# Testing the ADO Wiki Auto Update Agent

This document describes how to test the automated wiki update functionality.

## Overview

When a Pull Request is merged to the `master` branch, the webhook automatically:

1. Receives the PR completed event from Azure DevOps
2. Extracts PR details (title, description, author, reviewers, work items)
3. Generates markdown content for the wiki
4. Creates/updates a wiki page at `/Release-Notes/YYYY/MM/RepositoryName`

## Test Scenarios

### Scenario 1: Basic PR Merge
- Create a feature branch
- Make changes
- Create PR to master
- Merge the PR
- Verify wiki page is created

### Scenario 2: PR with Work Items
- Link work items to the PR
- Merge the PR
- Verify work items appear in wiki

### Scenario 3: PR with Multiple Reviewers
- Add multiple reviewers
- Get approvals
- Merge the PR
- Verify reviewers appear in wiki

## Expected Wiki Output

The generated wiki page will include:

- PR Title and ID
- Merge date and time
- Author information
- Reviewer list with approval status
- Linked work items
- PR description

## Troubleshooting

If the wiki is not updated:

1. Check the Azure Function logs
2. Verify the webhook is configured correctly
3. Ensure the PAT has wiki write permissions
4. Check that the target branch filter is set to `master`

---
*This file was created to test the webhook integration.*
