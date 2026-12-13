$ErrorActionPreference = "Stop"
$BeforeLocation = Get-Location
$GitTag = "32.0.0"

try {
    $ObsFolder = Join-Path $PSScriptRoot "obs-studio"

    if (Test-Path -Path $ObsFolder) {
        Set-Location $ObsFolder
        git fetch origin --tags
        if ($LASTEXITCODE -ne 0) { throw "Failed to fetch OBS tags." }
    } else {
        git clone https://github.com/obsproject/obs-studio $ObsFolder
        if ($LASTEXITCODE -ne 0) { throw "Failed to clone OBS." }
        Set-Location $ObsFolder
    }

    git checkout --detach "refs/tags/$GitTag"
    if ($LASTEXITCODE -ne 0) { throw "Failed to check out OBS $GitTag." }

    # Create obsconfig.h in libobs folder
    $LibObsFolder = './libobs'
    $ObsConfigPath = Join-Path $LibObsFolder 'obsconfig.h'

    if (Test-Path -Path $LibObsFolder) {
        if (-not (Test-Path -Path $ObsConfigPath)) {
            Write-Host "Creating obsconfig.h in libobs folder..."
            '#pragma once' | Out-File -FilePath $ObsConfigPath -Encoding ascii
            Write-Host "obsconfig.h created successfully at: $ObsConfigPath"
        } else {
            Write-Host "obsconfig.h already exists at: $ObsConfigPath"
        }
    } else {
        throw "libobs folder not found at expected location: $LibObsFolder"
    }
}
finally {
    Set-Location $BeforeLocation
}
