# Validation status — 15 December 2026

This is a development alpha source package, not a verified installable release.

| Check | Result |
|---|---|
| Project content and source references, manifest, PDC defaults, XML parsing, capability restrictions | 30 checks passed on Linux |
| Filename safety, Unicode, page dimensions and resource limits | 11 checks passed using .NET SDK 8.0.428 on Linux |
| Git whitespace/diff check | Passed |
| Full UWP app compilation | Not run: this environment has no Windows MSBuild/UWP toolchain |
| Package signing and deployment | Not run |
| Actual Windows printer registration, job activation and rendering | Not run |
| Concurrent print jobs and cancellation under the Windows spooler | Not run |
| GitHub Actions | Workflow supplied; not run because no target repository was provided |

Run `docs/WINDOWS-TESTS.md` before claiming a working release. Passing the source checks does not establish Windows compatibility or print-output fidelity. No signed installer or executable is included.
