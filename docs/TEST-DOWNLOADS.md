# Versioned test downloads

The original source versions are preserved in Git history. The following successful build runs contain their corresponding test downloads.

| Version | Build download | Exact source |
|---|---|---|
| 0.1.0.0 | [Build 5](https://github.com/TechTonic15/print-to-image/actions/runs/49546637079) | [7c36d0c](https://github.com/TechTonic15/print-to-image/tree/7c36d0cea6d717a2cdee984e631707a7a9d8d556) |
| 0.1.1.0 | [Build 7](https://github.com/TechTonic15/print-to-image/actions/runs/49750255058) | [dee21dc](https://github.com/TechTonic15/print-to-image/tree/dee21dc2f323f381b7072c9441e38eb96ae86158) |
| 0.1.2.0 | [Build 9](https://github.com/TechTonic15/print-to-image/actions/runs/49759065061) | [34525c8](https://github.com/TechTonic15/print-to-image/tree/34525c82b3e6f00adde0ce1ca700e8e38df587de) |
| 0.1.3.0 | [Build 10](https://github.com/TechTonic15/print-to-image/actions/runs/49804664835) | [0d11ea9](https://github.com/TechTonic15/print-to-image/tree/0d11ea917febc9a285df670c9181ca843b2ab0af) |

Open Artifacts and select the unsigned-development ZIP for local testing. Version 0.1.0.0 predates versioned download names and the development installer; it also has a known missing-printer-queue issue. Versions 0.1.2.0 and 0.1.3.0 additionally have Release-validation outputs, which are not signed installers.

## Permanent binary archive status

Pending: the Preserve test builds workflow downloaded the original archive, but GitHub rejected release creation with HTTP 403, Resource not accessible by integration. No permanent release assets have been published. The browser fallback required sign-in, which was declined.

Current Actions artifacts expire in March 2027 (15 March for the December 15 build; 16 March for the December 16 builds). Git history remains available independently.

The archive script and docs/test-builds.json record exact artifact IDs and source commits. Once release creation is available, run the workflow to publish versioned prereleases with SHA-256 checksums. It never overwrites existing published releases or assets. Do not assume the archive is complete until the workflow succeeds and releases are visible.

For testing, extract the development ZIP and run its included versioned installer in Windows PowerShell with Developer Mode enabled. Older versions sharing the same identity may require uninstalling a newer version first, which resets app preferences but does not delete exported images. Version 0.1.3.0 uses a different identity from earlier versions.
