[CmdletBinding()]
param([string]$PackagePath)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

# This script registers only this app for the current user. It does not alter
# certificates, execution policy, printer drivers, registry settings or services.
$mode = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock' -ErrorAction SilentlyContinue
if (!$mode -or !$mode.PSObject.Properties['AllowDevelopmentWithoutDevLicense'] -or $mode.AllowDevelopmentWithoutDevLicense -ne 1) {
    throw 'Enable Developer Mode in Windows Settings, then run this script again.'
}
if ((Get-Service Spooler).Status -ne 'Running') { throw 'The Print Spooler is not running.' }
if (!$PackagePath) {
    $found = @(Get-ChildItem $PSScriptRoot -Recurse -File | Where-Object { $_.Name -like 'PrintToImage_*.msix' -or $_.Name -like 'PrintToImage_*.appx' })
    if ($found.Count -ne 1) { throw 'Keep this script beside the extracted artifact folders, or specify -PackagePath with the new MSIX path.' }
    $PackagePath = $found[0].FullName
}
$PackagePath = (Resolve-Path $PackagePath).Path
$old = Get-AppxPackage -Name 'PrintToImage.OpenSource'
if ($old -and !$old.IsDevelopmentMode) { throw 'A packaged installation already exists. Uninstall it through Windows Settings before using development registration.' }

Add-Type -AssemblyName System.IO.Compression.FileSystem
$destination = Join-Path $env:LOCALAPPDATA ('PrintToImage-Dev-' + [guid]::NewGuid().ToString('N'))
[System.IO.Compression.ZipFile]::ExtractToDirectory($PackagePath, $destination)
$manifestPath = Join-Path $destination 'AppxManifest.xml'
[xml]$manifest = Get-Content $manifestPath -Raw
if ($manifest.Package.Identity.Name -ne 'PrintToImage.OpenSource' -or [version]$manifest.Package.Identity.Version -lt [version]'0.1.1.0') {
    throw 'Use the Print to Image 0.1.1.0 or newer package.'
}

# Install signed Microsoft dependencies separately; -Register expects loose
# manifests, not dependency .appx archives. Skip equal or newer installed versions.
$dependencyFolder = Join-Path (Split-Path $PackagePath -Parent) 'Dependencies\x64'
if (Test-Path $dependencyFolder) {
    foreach ($dependency in Get-ChildItem $dependencyFolder -File | Where-Object { $_.Extension -in '.appx', '.msix' }) {
        $archive = [System.IO.Compression.ZipFile]::OpenRead($dependency.FullName)
        try {
            $reader = [System.IO.StreamReader]::new($archive.GetEntry('AppxManifest.xml').Open())
            try { [xml]$depManifest = $reader.ReadToEnd() } finally { $reader.Dispose() }
        } finally { $archive.Dispose() }
        $identity = $depManifest.Package.Identity
        $available = @(Get-AppxPackage -Name $identity.Name | Where-Object {
            [version]$_.Version -ge [version]$identity.Version -and $_.Architecture.ToString() -in @('X64', 'Neutral')
        })
        if ($available.Count -eq 0) { Add-AppxPackage -Path $dependency.FullName -ErrorAction Stop }
    }
}

if ($old) {
    Write-Host 'Replacing the previous development registration (format/DPI preferences will reset). Exported images are unaffected.'
    Remove-AppxPackage -Package $old.PackageFullName -ErrorAction Stop
}
Add-AppxPackage -Register -Path $manifestPath -ErrorAction Stop
$installed = Get-AppxPackage -Name 'PrintToImage.OpenSource'
if (!$installed -or [version]$installed.Version -ne [version]$manifest.Package.Identity.Version) { throw 'Updated app registration could not be verified.' }
Write-Host "App version $($installed.Version) registered. Checking the printer queue..."
$queue = $null
for ($attempt = 0; $attempt -lt 20; $attempt++) {
    $queue = Get-Printer -Name 'Print to Image' -ErrorAction SilentlyContinue
    if ($queue) { break }
    Start-Sleep -Seconds 1
}
if (!$queue) {
    throw "The app registered, but Windows still did not create the printer queue. Keep $destination and report this result; installation is not verified."
}
Write-Host 'Printer queue verified. Reopen your application and try Ctrl+P -> Print to Image.' -ForegroundColor Green
Write-Host "Keep this app folder: $destination"
