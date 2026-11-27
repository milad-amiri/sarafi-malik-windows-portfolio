
param(
    [switch]$Quiet
)

$ErrorActionPreference = "Stop"

$SuiteRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$Documents = [Environment]::GetFolderPath("MyDocuments")

if ([string]::IsNullOrWhiteSpace($Documents)) {
    $Documents = $env:USERPROFILE
}

$BackupRoot = Join-Path $Documents "SarafiMalik_Data_Backups"
$Stamp = Get-Date -Format "yyyy-MM-dd_HH-mm-ss"
$Destination = Join-Path $BackupRoot $Stamp

$Program1Data = Join-Path $SuiteRoot "01_SarafiMalek\Data"
$Program2Data = Join-Path $SuiteRoot "02_CustomerDebt\Data"

New-Item -ItemType Directory -Force -Path $Destination | Out-Null

function Copy-DataFolder {
    param(
        [string]$Source,
        [string]$Name
    )

    $Target = Join-Path $Destination $Name
    New-Item -ItemType Directory -Force -Path $Target | Out-Null

    if (Test-Path $Source) {
        Get-ChildItem -LiteralPath $Source -Force -ErrorAction SilentlyContinue |
            ForEach-Object {
                Copy-Item -LiteralPath $_.FullName -Destination $Target -Recurse -Force
            }
    }
}

Copy-DataFolder -Source $Program1Data -Name "01_SarafiMalek_Data"
Copy-DataFolder -Source $Program2Data -Name "02_CustomerDebt_Data"

$Manifest = @"
Sarafi Malik Suite Data Backup
Created: $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")
Computer: $env:COMPUTERNAME

Program 1 Data:
$Program1Data

Program 2 Data:
$Program2Data

IMPORTANT:
Keep the entire Data folders when restoring.
Program 1 receipt uniqueness depends on files such as:
- sarafi_malek_data.json
- issued_receipt_numbers.txt
- receipt_sequence.txt

Program 2 debt history depends on:
- customer_debts.json
- sarafi_source_path.txt (optional; auto-detection also works)
"@

$Manifest |
    Out-File -FilePath (Join-Path $Destination "BACKUP_INFO.txt") -Encoding UTF8 -Force

# Keep the newest 60 automatic snapshots.
$Snapshots =
    Get-ChildItem -LiteralPath $BackupRoot -Directory -ErrorAction SilentlyContinue |
    Sort-Object LastWriteTime -Descending

if ($Snapshots.Count -gt 60) {
    $Snapshots |
        Select-Object -Skip 60 |
        Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
}

if (-not $Quiet) {
    Add-Type -AssemblyName System.Windows.Forms

    [System.Windows.Forms.MessageBox]::Show(
        "Backup completed.`n`n$Destination",
        "Sarafi Malik Data Backup",
        [System.Windows.Forms.MessageBoxButtons]::OK,
        [System.Windows.Forms.MessageBoxIcon]::Information
    ) | Out-Null
}
