# Maintenance backlog

## Next version: GitHub Actions Node.js runtime warning

Reported by the user on 16 December 2026 after successful build #7.

GitHub reports that actions/checkout@v4, actions/setup-dotnet@v4 and actions/upload-artifact@v4 target deprecated Node.js 20 and are being forced to run on Node.js 24.

Before distributing the next version:

- Check each action's official release notes and supported Node.js 24 version.
- Update the three action references in .github/workflows/build.yml, accounting for migration requirements.
- Run the Windows workflow and verify compilation, tests, package-resource checks and versioned artifact upload.
- Confirm this deprecation warning no longer appears; record the tested versions here.

Status: action references updated in v0.1.2.0 to checkout@v6, setup-dotnet@v5 and upload-artifact@v6, each declaring Node.js 24. Check the corresponding Windows workflow result for validation.

Reference supplied with the warning: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
