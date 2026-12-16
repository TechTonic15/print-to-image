[CmdletBinding()]
param([ValidateSet('Debug','Release')][string]$Configuration = 'Debug', [string]$CertificateThumbprint,
    [ValidateSet('SideloadOnly','StoreUpload')][string]$PackageMode = 'SideloadOnly')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
if (!(Test-Path $vswhere)) { throw 'Install Visual Studio with Universal Windows Platform development tools and Windows SDK 10.0.26100.0.' }
$msbuild = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (!$msbuild) { throw 'MSBuild was not found.' }
$arguments = @((Join-Path $root 'src\PrintToImage\PrintToImage.csproj'), '/restore', '/m', "/p:Configuration=$Configuration", '/p:Platform=x64', "/p:UapAppxPackageBuildMode=$PackageMode", '/p:AppxBundle=Never')
if ($CertificateThumbprint) {
    $arguments += '/p:AppxPackageSigningEnabled=true'
    $arguments += "/p:PackageCertificateThumbprint=$CertificateThumbprint"
} else { $arguments += '/p:AppxPackageSigningEnabled=false' }
& $msbuild @arguments
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE." }
Write-Host "Packages: $root\artifacts"
