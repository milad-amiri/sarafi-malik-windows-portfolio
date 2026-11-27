
$Documents = [Environment]::GetFolderPath("MyDocuments")
if ([string]::IsNullOrWhiteSpace($Documents)) {
    $Documents = $env:USERPROFILE
}
$BackupRoot = Join-Path $Documents "SarafiMalik_Data_Backups"
New-Item -ItemType Directory -Force -Path $BackupRoot | Out-Null
Start-Process explorer.exe $BackupRoot
