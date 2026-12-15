# Validation status — 15 December 2026

This is a development alpha, not a production-tested printer.

## Version 0.1.0

Windows Debug/x64 compilation and packaging passed with zero warnings/errors, 30 structural checks and 11 output-rule checks: [build](https://github.com/TechTonic15/print-to-image/actions/runs/49546637079).

A user registered the unsigned app successfully in Developer Mode on Windows build 26300.10251, AMD64. The spooler was running, but the printer queue was absent. App registration alone did not demonstrate a working printer.

## Version 0.1.1

The printer DisplayName now references a compiled PRI string, and the manifest includes a print-support extension with a ticket-validation background task. CI verifies these entries inside the built package and dumps resources.pri to check the actual name resource. The included development installer checks the queue before reporting success.

See the [latest Windows workflow](https://github.com/TechTonic15/print-to-image/actions/workflows/build.yml) for compilation, structure, output-rule and package-resource results for this revision.

Actual printer creation on the user's machine, job activation, rendered image output, concurrent jobs and cancellation remain unverified. Run [the Windows acceptance checklist](WINDOWS-TESTS.md) before claiming end-to-end printer functionality.
