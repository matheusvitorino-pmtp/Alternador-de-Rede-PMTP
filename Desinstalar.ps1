param(
    [switch]$RemoveConfig
)

$ErrorActionPreference = 'Stop'
$serviceName = 'AlternadorRedePMTP'

$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = New-Object Security.Principal.WindowsPrincipal($identity)
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    throw 'Execute este script em um PowerShell aberto como administrador.'
}

Write-Host 'Parando e removendo o servico...'
$service = Get-Service -Name $serviceName -ErrorAction SilentlyContinue
if ($service) {
    Stop-Service -Name $serviceName -Force -ErrorAction SilentlyContinue
    Start-Sleep -Milliseconds 500
    & sc.exe delete $serviceName | Out-Null
    Start-Sleep -Milliseconds 800
}

Write-Host 'Removendo atalhos...'
$desktop = [Environment]::GetFolderPath('Desktop')
$startMenu = Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs'
Remove-Item (Join-Path $desktop 'Alternador de Rede PMTP.lnk') -Force -ErrorAction SilentlyContinue
Remove-Item (Join-Path $startMenu 'Alternador de Rede PMTP.lnk') -Force -ErrorAction SilentlyContinue

Write-Host 'Removendo arquivos do aplicativo...'
$destDir = Join-Path $env:ProgramFiles 'AlternadorRedePMTP'
Remove-Item $destDir -Recurse -Force -ErrorAction SilentlyContinue

$dataDir = Join-Path $env:ProgramData 'AlternadorRedePMTP'
if ($RemoveConfig) {
    Write-Host 'Removendo configuracao e logs...'
    Remove-Item $dataDir -Recurse -Force -ErrorAction SilentlyContinue
}
else {
    Write-Host ('Configuracao e logs mantidos em: ' + $dataDir)
    Write-Host 'Use -RemoveConfig para apagar tambem a configuracao e os logs.'
}

Write-Host 'Desinstalacao concluida.'
