# Versioned test downloads

Use [GitHub Releases](https://github.com/TechTonic15/print-to-image/releases) for retained test builds. Each prerelease links to the exact source commit and contains versioned ZIP files plus SHA256SUMS.txt. These do not expire with Actions artifacts.

| Tag | Purpose |
|---|---|
| v0.1.0.0-test | Historical baseline; known missing-printer-queue issue |
| v0.1.1.0-test | Printer registration corrections |
| v0.1.2.0-test | Selected app icon; development and Release-validation packages |
| v0.1.3.0-test | Print 2 Image name and Techtonic Store identity; development and Release-validation packages |

For normal testing, download the newest **unsigned-development.zip**, extract it and run the included versioned installer with Windows PowerShell and Developer Mode enabled. Version 0.1.0.0 predates that script. Release-validation ZIPs are not signed installers. Store .msixupload packages are for Partner Center, not local installation.

Earlier versions are retained deliberately, including known bugs. Newer installations of the same package identity may need to be uninstalled before testing older versions. Uninstalling resets app preferences; exported images remain.

To retain another tested build, append its verified version, source commit and artifact IDs to docs/test-builds.json before the artifacts expire. The Preserve test builds workflow creates a new prerelease. Existing published assets and tags are not overwritten.
