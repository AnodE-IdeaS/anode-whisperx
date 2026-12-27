# AnodE WhisperX -- one-line installer for Windows PowerShell.
#
#   irm https://raw.githubusercontent.com/AnodE-IdeaS/anode-whisperx/main/install/get.ps1 | iex
#
# What it does, step by step (nothing else):
#   1. works out your Windows architecture (x64 or ARM64);
#   2. downloads the matching package from the project's GitHub Releases page;
#   3. unpacks it into a temporary folder;
#   4. starts the installer (anode-whisperx-setup.exe), which explains every step before doing it.
# Nothing is sent anywhere; no administrator rights are needed (except an optional
# Microsoft Visual C++ runtime, which Windows asks you to approve).

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'   # the progress bar makes Invoke-WebRequest very slow
if ($PSVersionTable.PSVersion.Major -lt 6) {
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
}

$repo = 'AnodE-IdeaS/anode-whisperx'
function Say($t) { Write-Host "==> $t" -ForegroundColor Cyan }

$arch = if ($env:PROCESSOR_ARCHITECTURE -eq 'ARM64' -or $env:PROCESSOR_ARCHITEW6432 -eq 'ARM64') { 'arm64' } else { 'x64' }
$name = "AnodE-WhisperX-windows-$arch.zip"
$url  = "https://github.com/$repo/releases/latest/download/$name"
$tmp  = Join-Path $env:TEMP ("awx-" + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Path $tmp | Out-Null

Say "Your system: Windows ($arch)"
Say "Downloading $name (about 60 MB) from GitHub Releases..."
$zip = Join-Path $tmp $name
$ok = $false
$curl = Get-Command curl.exe -ErrorAction SilentlyContinue
if ($curl) {
    & $curl.Source -fL --retry 5 --retry-delay 3 --connect-timeout 20 --progress-bar -o $zip $url
    if ($LASTEXITCODE -eq 0 -and (Test-Path $zip) -and (Get-Item $zip).Length -gt 0) {
        $ok = $true
    }
}
if (-not $ok) {
    for ($i = 1; $i -le 5 -and -not $ok; $i++) {
        try {
            Invoke-WebRequest -Uri $url -OutFile $zip -UseBasicParsing -TimeoutSec 120
            if ((Test-Path $zip) -and (Get-Item $zip).Length -gt 0) { $ok = $true }
        } catch {
            Write-Host "  attempt $i failed: $($_.Exception.Message)"
            Start-Sleep -Seconds 3
        }
    }
}
if (-not $ok) {
    Write-Host "Download failed. Check your connection (or VPN) and run the line again." -ForegroundColor Red
    Remove-Item -Recurse -Force $tmp -ErrorAction SilentlyContinue
    return
}

Say "Unpacking..."
Expand-Archive -Path $zip -DestinationPath (Join-Path $tmp 'pkg') -Force
$setup = Get-ChildItem -Path (Join-Path $tmp 'pkg') -Filter 'anode-whisperx-setup.exe' -Recurse | Select-Object -First 1
if (-not $setup) {
    Write-Host "The package looks incomplete (anode-whisperx-setup.exe not found)." -ForegroundColor Red
    Remove-Item -Recurse -Force $tmp -ErrorAction SilentlyContinue
    return
}
Get-ChildItem -Path (Join-Path $tmp 'pkg') -Recurse | Unblock-File -ErrorAction SilentlyContinue

Say "Starting the installer. It explains each step before doing it."
Write-Host ""
Push-Location $setup.DirectoryName
try { & $setup.FullName install @args } finally { Pop-Location }
Remove-Item -Recurse -Force $tmp -ErrorAction SilentlyContinue
