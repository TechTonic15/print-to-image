[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$cert = New-SelfSignedCertificate -Type Custom -Subject 'CN=4A6F6BE0-FD05-4CB2-B843-88F016D8C12F' -FriendlyName 'Print 2 Image development only' -KeyUsage DigitalSignature -KeyExportPolicy NonExportable -CertStoreLocation 'Cert:\CurrentUser\My' -HashAlgorithm SHA256 -KeyLength 2048 -NotAfter (Get-Date).AddYears(1) -TextExtension @('2.5.29.37={text}1.3.6.1.5.5.7.3.3', '2.5.29.19={text}')
$root = Split-Path $PSScriptRoot -Parent
$out = Join-Path $root 'artifacts'
New-Item $out -ItemType Directory -Force | Out-Null
Export-Certificate -Cert $cert -FilePath (Join-Path $out 'PrintToImage-Dev.cer') | Out-Null
Write-Host 'Development signing certificate created. It has NOT been trusted or installed for you.'
Write-Host "Thumbprint: $($cert.Thumbprint)"
Write-Host "Build: .\scripts\Build.ps1 -CertificateThumbprint $($cert.Thumbprint)"
Write-Host 'For local testing only, import the exported .cer into Local Machine > Trusted People using certlm.msc (administrator required), then install the signed package.'
Write-Host 'Do not use this development certificate for public distribution.'
