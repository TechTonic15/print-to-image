# Validation status — 15 December 2026

This is a development alpha with a verified Windows build, not a production-tested printer.

| Check | Result |
|---|---|
| Project references, manifest, PDC defaults, XML parsing and capability restrictions | 30 checks passed on Linux and the Windows GitHub runner |
| Filename safety, Unicode, page dimensions and resource limits | 11 checks passed on Linux and Windows |
| Git whitespace/diff check | Passed |
| Full UWP app compilation | Passed, Debug/x64, Windows SDK 10.0.26100.0 |
| AppX package generation | Passed; unsigned development artifact uploaded |
| Compiler/build summary | 0 warnings, 0 errors |
| Signing and deployment on a user's machine | Not run |
| Actual printer registration, job activation and rendered image output | Not run |
| Concurrent jobs and cancellation under the Windows spooler | Not run |

Verified source commit: `7c36d0cea6d717a2cdee984e631707a7a9d8d556`.

[Successful Windows workflow](https://github.com/TechTonic15/print-to-image/actions/runs/49546637079)

Artifact: `PrintToImage-x64-unsigned-development` (64,811,165 bytes). GitHub currently reports retention until 15 March 2027; rerun the build when an artifact has expired.

This result follows corrections to the packaging-property scope, PDF namespace, export-control disabling and UWP identity declaration. Documentation updates after this verified commit do not change application code.

Run [the Windows acceptance checklist](WINDOWS-TESTS.md) before claiming end-to-end printer functionality. The unsigned package needs appropriate signing/developer deployment; it is not a consumer installer.
