
Add-Type -AssemblyName System.Windows.Forms

$ErrorActionPreference = "Stop"

$AppDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$Source = Join-Path $AppDir "SarafiMalek.cs"
$Exe = Join-Path $AppDir "SarafiMalek.exe"
$Log = Join-Path $AppDir "BuildLog.txt"

function Find-Csc {
    $paths = @(
        "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe",
        "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    )

    foreach ($p in $paths) {
        if (Test-Path $p) { return $p }
    }

    return $null
}

try {
    $needsBuild = -not (Test-Path $Exe)

    if (-not $needsBuild) {
        $needsBuild =
            (Get-Item $Source).LastWriteTimeUtc -gt
            (Get-Item $Exe).LastWriteTimeUtc
    }

    if ($needsBuild) {
        $csc = Find-Csc

        if (-not $csc) {
            [System.Windows.Forms.MessageBox]::Show(
                "کامپایلر داخلی .NET Framework در ویندوز پیدا نشد.`n.NET Framework 4.x باید روی ویندوز فعال باشد.",
                "صرافی مالک",
                [System.Windows.Forms.MessageBoxButtons]::OK,
                [System.Windows.Forms.MessageBoxIcon]::Error
            ) | Out-Null

            exit 1
        }

        if (Test-Path $Log) {
            Remove-Item $Log -Force -ErrorAction SilentlyContinue
        }

        $arguments = @(
            "/nologo",
            "/target:winexe",
            "/platform:x86",
            "/optimize+",
            "/utf8output",
            "/out:$Exe",
            "/reference:System.dll",
            "/reference:System.Core.dll",
            "/reference:System.Drawing.dll",
            "/reference:System.Windows.Forms.dll",
            "/reference:System.Web.Extensions.dll",
            $Source
        )

        $buildOutput = & $csc @arguments 2>&1
        $exitCode = $LASTEXITCODE

        if ($buildOutput) {
            $buildOutput | Out-File -FilePath $Log -Encoding UTF8 -Force
        }

        if ($exitCode -ne 0 -or -not (Test-Path $Exe)) {
            [System.Windows.Forms.MessageBox]::Show(
                "ساخت برنامه انجام نشد.`nفایل BuildLog.txt را برای من بفرست.",
                "صرافی مالک",
                [System.Windows.Forms.MessageBoxButtons]::OK,
                [System.Windows.Forms.MessageBoxIcon]::Error
            ) | Out-Null

            exit 1
        }

        if (Test-Path $Log) {
            $content = Get-Content -Raw $Log -ErrorAction SilentlyContinue

            if ([string]::IsNullOrWhiteSpace($content)) {
                Remove-Item $Log -Force -ErrorAction SilentlyContinue
            }
        }
    }


    # Optional Wacom STU-430/540 integration.
    # The STU SDK is free from Wacom. When installed, this block detects
    # the official .NET interop library and builds the signature helper.
    $WacomDir = Join-Path $AppDir "WacomSTU"
    $WacomSource = Join-Path $WacomDir "WacomSTUHelper.cs"
    $WacomHelper = Join-Path $WacomDir "SarafiMalek.WacomSTU.dll"
    $WacomLog = Join-Path $WacomDir "WacomBuildLog.txt"

    $InteropCandidates = @(
        "$env:ProgramFiles(x86)\Wacom STU SDK\COM\bin\Win32\Interop.wgssSTU.dll",
        "$env:ProgramFiles\Wacom STU SDK\COM\bin\Win32\Interop.wgssSTU.dll"
    )

    $WacomInterop = $null

    foreach ($candidate in $InteropCandidates) {
        if ($candidate -and (Test-Path $candidate)) {
            $WacomInterop = $candidate
            break
        }
    }

    if ($WacomInterop -and (Test-Path $WacomSource)) {
        $wacomNeedsBuild =
            -not (Test-Path $WacomHelper)

        if (-not $wacomNeedsBuild) {
            $wacomNeedsBuild =
                (Get-Item $WacomSource).LastWriteTimeUtc -gt
                (Get-Item $WacomHelper).LastWriteTimeUtc
        }

        if ($wacomNeedsBuild) {
            if (Test-Path $WacomLog) {
                Remove-Item $WacomLog -Force -ErrorAction SilentlyContinue
            }

            $wacomArguments = @(
                "/nologo",
                "/target:library",
                "/platform:x86",
                "/optimize+",
                "/utf8output",
                "/out:$WacomHelper",
                "/reference:System.dll",
                "/reference:System.Core.dll",
                "/reference:System.Drawing.dll",
                "/reference:System.Windows.Forms.dll",
                "/reference:$WacomInterop",
                $WacomSource
            )

            $wacomOutput = & $csc @wacomArguments 2>&1
            $wacomExit = $LASTEXITCODE

            if ($wacomOutput) {
                $wacomOutput |
                    Out-File -FilePath $WacomLog -Encoding UTF8 -Force
            }

            if ($wacomExit -eq 0 -and (Test-Path $WacomHelper)) {
                Copy-Item $WacomInterop (Join-Path $WacomDir "Interop.wgssSTU.dll") -Force

                if (Test-Path $WacomLog) {
                    $wacomText =
                        Get-Content -Raw $WacomLog -ErrorAction SilentlyContinue

                    if ([string]::IsNullOrWhiteSpace($wacomText)) {
                        Remove-Item $WacomLog -Force -ErrorAction SilentlyContinue
                    }
                }
            }
        }
    }

    Start-Process -FilePath $Exe -WorkingDirectory $AppDir
}
catch {
    [System.Windows.Forms.MessageBox]::Show(
        "برنامه اجرا نشد.`n`n$($_.Exception.Message)",
        "صرافی مالک",
        [System.Windows.Forms.MessageBoxButtons]::OK,
        [System.Windows.Forms.MessageBoxIcon]::Error
    ) | Out-Null
}
