# Print 2 Image

A small, offline Windows virtual printer that saves printed pages as PNG or JPG.

**Status: 0.1.3 development alpha — printer registration fix; real printing still requires testing.**
Version 0.1.0 registered the app but failed to create the printer queue on a user's Windows build 26300.10251. Version 0.1.3 uses a compiled printer-name resource and includes the print-support extension. CI checks the compiled package resources as well as the source and output rules. See [validation status](docs/VALIDATION.md).

[Download the latest successful Windows build](https://github.com/TechTonic15/print-to-image/actions/workflows/build.yml). Open its **Artifacts → Print2Image-v<version>-x64-build<run>.<attempt>-unsigned-development** (GitHub sign-in may be required).

Downloads include the full Windows package version and unique workflow run/attempt in their filenames, for example `Print2Image-v0.1.3.0-x64-build7.1-unsigned-development.zip`. The installer is also versioned. A `BUILD-INFO-v<version>.txt` inside each download records its source commit. The manifest supplies the version automatically; application changes must increment it before distributing another version.

### Install for testing without a certificate

1. Download the **0.1.3 or newer** artifact and extract the ZIP into a new folder.
2. Enable **Developer Mode** in Windows Settings.
3. Open PowerShell in the extracted folder containing `Install-Print2Image-v0.1.3.0.ps1` and run:

   ```powershell
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Install-Print2Image-v0.1.3.0.ps1
   ```

4. Wait for **Printer queue verified**, then reopen your printing application and select **Print 2 Image**.

The execution-policy override applies only to this PowerShell process. The script installs required Microsoft runtime packages, replaces an existing development registration of this app, and checks the actual printer queue. Replacing the old app resets its format/DPI preferences; exported images are unaffected. Keep the app folder it creates under `%LOCALAPPDATA%`. If it reports that the queue is missing, installation has **not** been verified. Do not double-click the unsigned MSIX in App Installer.

## Microsoft Store package

The app is associated with **Techtonic.Print2Image**, publisher **Techtonic**, Store ID **9PPM7JD298WG**. Download the successful **Print 2 Image Store package** workflow artifact and upload the contained .appxupload/.msixupload file to Partner Center. See [Store submission instructions](docs/STORE-RELEASE.md).

Version 0.1.3.0 renames the app and printer to Print 2 Image and retains the selected printer/photo icon. This Store identity is separate from the older PrintToImage.OpenSource development app.

## How it works

1. Install the app package once.
2. In Word, Excel, your browser or another printable application, press **Ctrl+P**.
3. Select **Print 2 Image** and print.
4. Choose **PNG or JPG**, **150 / 300 / 600 DPI**, and a file name.
5. Click **Choose folder and save**.

The app creates a new folder under your selected location. A single page becomes `Report.png`; multiple pages become `Report-001.png`, `Report-002.png`, and so on. If the folder name already exists, Windows creates a unique folder. The app never silently replaces existing images. The window closes after successful export.

PNG is the default. JPG uses a white background and 92% quality. Format and resolution are remembered. Paper size, orientation and page range come from the source application's print dialog. Image dimensions and embedded DPI metadata match the selected resolution. Output is page-based; there is no long-webpage stitching.

## Requirements

- **Windows 11 24H2, build 26100 or later**, with current updates and Print Spooler enabled.
- This first build configuration targets **x64**. Windows 10 and older Windows 11 versions are unsupported. ARM64 has not been validated.
- An interactive desktop session: unattended/server printing is not implemented.

This uses Windows' modern Print Support App virtual-printer extension. Installation registers the printer queue; removal of the app removes the registration. It does not install a legacy printer driver or depend on Ghostscript, PDFCreator, a PDF watcher or a cloud service.

## Build and try it

Install Visual Studio 2022 with **Universal Windows Platform development**, C# UWP tools, and **Windows SDK 10.0.26100.0**. If that workload is missing, select the UWP components individually in Visual Studio Installer. Use MSBuild/Visual Studio, not `dotnet build`, for the UWP application.

### Fastest developer route

1. Enable Windows Developer Mode.
2. Open `PrintToImage.sln` in Visual Studio.
3. Select **Debug / x64**, restore NuGet packages, then deploy the **PrintToImage** project to Local Machine.
4. Confirm **Print 2 Image** appears in Windows Settings → Bluetooth & devices → Printers & scanners.
5. Print one page from Notepad, then follow [the Windows test checklist](docs/WINDOWS-TESTS.md).

The Start-menu app shows usage instructions; it is not a standalone PDF converter.

### Build an unsigned development package

From PowerShell in the repository root:

```powershell
.\scripts\Build.ps1
```

Output is under `artifacts/`. Unsigned packages are build artifacts, not ready-to-install public releases. GitHub Actions runs the checks and attempts the same Windows build on pushes and pull requests.

### Sign a package for your own test machine

```powershell
.\scripts\New-DevCertificate.ps1
# Copy the thumbprint printed by the script:
.\scripts\Build.ps1 -CertificateThumbprint YOUR_THUMBPRINT
```

The script creates a non-exportable private signing key in your current-user certificate store and exports only its public `.cer`. It does not install trust. For testing on your own machine, import that `.cer` into **Local Machine → Trusted People** with `certlm.msc` (administrator access required). Install the signed package with its generated installation script or App Installer; the generated script also handles required framework dependencies. Do not import the certificate into Trusted Root Certification Authorities.

For public distribution, use an appropriate trusted signing identity or the Microsoft Store. Change the manifest Publisher to match that identity. Do not publish private keys, test certificates or development builds as a stable release. A Release build is requested with `-Configuration Release` and also requires the UWP .NET Native toolchain.

## Get the source

```powershell
git clone https://github.com/TechTonic15/print-to-image.git
cd print-to-image
```

Open `PrintToImage.sln` and follow the developer build instructions above. Contributions can be submitted through a fork and pull request. Run the complete manual test checklist before tagging a release. The workflow uploads development artifacts; it does not publish a GitHub release automatically.

## Architecture

- `src/PrintToImage`: small UWP C# save window and Windows PDF-to-image rendering.
- `src/PrintToImage.Tasks`: background task receiving Windows print jobs. It accepts OXPS and PDF passthrough, converts OXPS to an internal PDF using Windows, then opens the save UI.
- `src/Shared`: per-session temporary storage and output validation.
- `Config/PrinterPdc.xml`: paper sizes, colour and orientation capabilities.

No `OutputFileTypes` is declared in the printer extension because the app owns the save UI and exports a set of images rather than one spooler-managed file. A folder picker grants access only to the chosen destination. Each print session has its own hashed temporary folder; a success marker is written only after all pages are saved. The background task uses this marker to report job completion and cleans up its temporary PDF after the UI closes.

## Limits and privacy

- Up to 500 pages per job, 40 megapixels per page, and 16,000 pixels per side. Oversized output is rejected before image files are created; lower the DPI to retry.
- Cancel is checked between rendering/encoding operations. A save canceled through the app removes its newly created output folder. Force-closing Windows or terminating the app can leave partial images or a temporary PDF; check your destination before retrying. OS temporary-storage cleanup is not guaranteed to happen immediately.
- No network capability, telemetry, account, advertising or document upload. The app keeps format/DPI preferences and the last background-error type, time and numeric error code, without document text or paths.
- Windows controls PDF/XPS rendering fidelity. Validate fonts, Arabic/RTL text, rotated pages and application-specific output on Windows.
- The alpha has no preview, TIFF, transparency, custom DPI, printer-preferences extension, automatic update service or commercial signing.

## Checks

```powershell
python tests/check_structure.py
dotnet run --project tests/OutputRules.Tests.csproj --configuration Release
```

The first command checks packaging references and printer declarations. The second runs 11 output-rule checks with .NET 8. Neither replaces a Windows spooler integration test.

See [CONTRIBUTING.md](CONTRIBUTING.md), [Windows tests](docs/WINDOWS-TESTS.md), and [validation status](docs/VALIDATION.md).

## License and references

MIT. See [LICENSE](LICENSE) and [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

- [Microsoft virtual-printer design guide](https://learn.microsoft.com/en-us/windows-hardware/drivers/devapps/print-support-app-v4-design-guide)
- [Virtual-printer package manifest](https://learn.microsoft.com/en-us/windows-hardware/drivers/devapps/msix-manifest-specification-print-support-virtual-printer)
- [Microsoft print-oem-samples](https://github.com/microsoft/print-oem-samples)
