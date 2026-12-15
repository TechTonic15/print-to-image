# Windows acceptance checks

Record Windows version/build, source-app version, package commit and architecture with each test. All items are pending until checked on Windows.

## Installation and queue

- Build Debug/x64, deploy, and verify one `Print to Image` queue appears.
- Open from Start; verify instructions and no enabled Save button before a job.
- Uninstall; verify the queue is removed. Reinstall and check there are no duplicate queues.
- Try installation on an older Windows build; it should be rejected by the manifest minimum version.

## Print and images

- Notepad: print a one-page document to PNG; verify one image in a new output folder.
- Edge: print a three-page PDF and a webpage to PNG and JPG; inspect every page.
- Word/Excel: print Arabic and English text, logos, tables and landscape pages.
- Page range 2–3: verify only those pages are exported and their order is correct.
- Letter at 300 DPI: verify 2550 × 3300 pixels; landscape should be 3300 × 2550.
- Check embedded DPI metadata at 150, 300 and 600; PNG signature and JPEG signature must match the extension.
- Check JPG has a white background and readable text.
- Repeat a job name; confirm the existing destination folder and files are untouched.
- Repeat with reserved names, slashes, Unicode, blank name and an 80-character name.
- Print two jobs from separate applications at once; ensure different temporary folders, windows and outputs.
- Verify the spooler clears a successful job after saving.

## Failure and cancellation

- Cancel the folder picker: the save window remains usable and no output is created.
- Cancel while exporting a long document: verify its new output folder is removed and retry works.
- Click Cancel before saving: job is canceled and temporary PDF removed.
- Close using X; verify the job does not report success without exported output.
- Choose a location without write access or disconnect a USB destination: show an error, retain a usable window, do not report success.
- Large A3/600-DPI page: reject the over-limit render before image output is created; retry at 300 DPI.
- More than 500 pages: show a useful error and permit closing.
- Force terminate the app during output: document any residual files; inspect the spooler status and recovery.
- Test on a machine with Windows Protected Print Mode enabled and record behavior; do not claim support until observed.

## Distribution gate

- Run both source checks and the Windows build workflow successfully.
- Test a signed Release package on a second clean Windows machine, including dependencies.
- Review package permissions, Microsoft dependency notices and signing identity.
- Publish a tagged release only after recording results and known limitations.
