[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$packages = @(Get-ChildItem (Join-Path $root 'artifacts') -Recurse -File | Where-Object { $_.Name -like 'PrintToImage_*.msix' -or $_.Name -like 'PrintToImage_*.appx' })
if ($packages.Count -ne 1) { throw "Expected one app package, found $($packages.Count)." }
$work = Join-Path ([System.IO.Path]::GetTempPath()) ('PrintToImage-Verify-' + [guid]::NewGuid())
Add-Type -AssemblyName System.IO.Compression.FileSystem
try {
    [System.IO.Compression.ZipFile]::ExtractToDirectory($packages[0].FullName, $work)
    [xml]$manifest = Get-Content (Join-Path $work 'AppxManifest.xml') -Raw
    [xml]$expected = Get-Content (Join-Path $root 'src\PrintToImage\Package.appxmanifest') -Raw
    foreach ($key in @('Name', 'Publisher', 'Version')) {
        if ($manifest.Package.Identity.$key -ne $expected.Package.Identity.$key) { throw "Packaged $key does not match the manifest." }
    }
    if ($manifest.Package.Properties.PublisherDisplayName -ne 'Techtonic') { throw 'Incorrect publisher display name.' }
    Write-Host "Verified identity: $($manifest.Package.Identity.Name), version $($manifest.Package.Identity.Version)"
    $printer = $manifest.SelectSingleNode("//*[local-name()='PrintSupportVirtualPrinter']")
    if ($printer.DisplayName -ne 'ms-resource:PrinterDisplayName') { throw 'Packaged printer name is not a resource reference.' }
    if (!$manifest.SelectSingleNode("//*[@Category='windows.printSupportExtension']")) { throw 'Packaged print-support extension is missing.' }
    $makepri = "${env:ProgramFiles(x86)}\Windows Kits\10\bin\10.0.26100.0\x64\makepri.exe"
    $dump = Join-Path $work 'resource-dump.xml'
    & $makepri dump /if (Join-Path $work 'resources.pri') /of $dump /o
    if ($LASTEXITCODE -ne 0) { throw 'Could not inspect compiled PRI resources.' }
    $text = Get-Content $dump -Raw
    if ($text -notmatch 'PrinterDisplayName' -or $text -notmatch 'Print 2 Image') { throw 'Compiled printer-name resource is missing.' }
    Write-Host 'Packaged printer registration and compiled name resource verified.'
} finally {
    if (Test-Path $work) { Remove-Item $work -Recurse -Force }
}
