[CmdletBinding()]
param(
    [ValidateNotNullOrEmpty()][string]$IdentityName = 'Techtonic.Print2Image',
    [ValidateNotNullOrEmpty()][string]$Publisher = 'CN=4A6F6BE0-FD05-4CB2-B843-88F016D8C12F',
    [ValidateNotNullOrEmpty()][string]$PublisherDisplayName = 'Techtonic'
)
$ErrorActionPreference = 'Stop'
if ($IdentityName -eq 'PrintToImage.OpenSource' -or $Publisher -eq 'CN=PrintToImage') {
    throw 'Supply the real Product identity values from Partner Center.'
}
if ($IdentityName -notmatch '^[A-Za-z0-9.-]{3,50}$' -or $Publisher -notmatch '^CN=') {
    throw 'Invalid Store identity. Copy the exact values from Partner Center.'
}
$root = Split-Path $PSScriptRoot -Parent
$path = Join-Path $root 'src\PrintToImage\Package.appxmanifest'
$original = [System.IO.File]::ReadAllBytes($path)
try {
    [xml]$manifest = Get-Content $path -Raw
    $manifest.Package.Identity.Name = $IdentityName
    $manifest.Package.Identity.Publisher = $Publisher
    $manifest.Package.Properties.PublisherDisplayName = $PublisherDisplayName
    $manifest.Save($path)
    & (Join-Path $PSScriptRoot 'Build.ps1') -Configuration Release -PackageMode StoreUpload
    & (Join-Path $PSScriptRoot 'Verify-Package.ps1')
    $uploads = @(Get-ChildItem (Join-Path $root 'artifacts') -Recurse -File | Where-Object { $_.Extension -in '.appxupload', '.msixupload' })
    if ($uploads.Count -ne 1) { throw "Expected exactly one Store upload package, found $($uploads.Count)." }
    $out = Join-Path $root 'store-upload'
    New-Item $out -ItemType Directory -Force | Out-Null
    $name = 'Print2Image-v' + $manifest.Package.Identity.Version + '-x64-Store' + $uploads[0].Extension
    Copy-Item $uploads[0].FullName (Join-Path $out $name)
    Get-FileHash (Join-Path $out $name) -Algorithm SHA256 | Format-List | Out-String | Set-Content (Join-Path $out 'SHA256.txt')
    Write-Host "Store upload prepared: $out\$name"
} finally {
    [System.IO.File]::WriteAllBytes($path, $original)
}
