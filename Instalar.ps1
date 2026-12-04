param(
    [switch]$NoShortcut
)

$ErrorActionPreference = 'Stop'
$serviceName = 'AlternadorRedePMTP'
$serviceDisplay = 'Alternador de Rede PMTP'

function Assert-Administrator {
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($identity)
    if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw 'Execute este script em um PowerShell aberto como administrador.'
    }
}

Assert-Administrator

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$sourceDir = $scriptDir
if (-not (Test-Path (Join-Path $sourceDir 'AlternadorRedePMTP.Service.exe'))) {
    $sourceDir = Join-Path $scriptDir 'bin'
}
if (-not (Test-Path (Join-Path $sourceDir 'AlternadorRedePMTP.Service.exe'))) {
    throw 'Arquivos do Alternador de Rede PMTP nao encontrados. Execute o build.ps1 antes.'
}

$destDir = Join-Path $env:ProgramFiles 'AlternadorRedePMTP'
$dataDir = Join-Path $env:ProgramData 'AlternadorRedePMTP'
$logDir = Join-Path $dataDir 'logs'

Write-Host 'Parando servico existente...'
$existing = Get-Service -Name $serviceName -ErrorAction SilentlyContinue
if ($existing) {
    Stop-Service -Name $serviceName -Force -ErrorAction SilentlyContinue
    Start-Sleep -Milliseconds 500
    & sc.exe delete $serviceName | Out-Null
    Start-Sleep -Milliseconds 800
}

Write-Host 'Copiando arquivos...'
New-Item -ItemType Directory -Force -Path $destDir | Out-Null
New-Item -ItemType Directory -Force -Path $dataDir | Out-Null
New-Item -ItemType Directory -Force -Path $logDir | Out-Null
Copy-Item (Join-Path $sourceDir '*') $destDir -Recurse -Force

$configPath = Join-Path $dataDir 'config.json'
if (-not (Test-Path $configPath)) {
    $example = Join-Path $sourceDir 'config.exemplo.json'
    if (-not (Test-Path $example)) {
        $example = Join-Path $destDir 'config.exemplo.json'
    }
    if (-not (Test-Path $example)) {
        throw 'config.exemplo.json nao encontrado.'
    }
    Copy-Item $example $configPath
    Write-Host 'Configuracao inicial criada. Abra o aplicativo e clique em Configurar.'
}

Write-Host 'Ajustando permissoes...'
& icacls.exe $dataDir /inheritance:r | Out-Null
& icacls.exe $dataDir /grant:r '*S-1-5-18:(OI)(CI)F' | Out-Null
& icacls.exe $dataDir /grant:r '*S-1-5-32-544:(OI)(CI)F' | Out-Null
& icacls.exe $dataDir /grant:r '*S-1-5-32-545:(OI)(CI)RX' | Out-Null

Write-Host 'Criando servico...'
$serviceExe = Join-Path $destDir 'AlternadorRedePMTP.Service.exe'
$binaryPath = '"' + $serviceExe + '"'

try {
    New-Service -Name $serviceName -BinaryPathName $binaryPath -DisplayName $serviceDisplay -StartupType Automatic | Out-Null
}
catch {
    & sc.exe create $serviceName ('binPath= ' + $binaryPath) 'start= auto' ('DisplayName= ' + $serviceDisplay) | Out-Null
}

& sc.exe description $serviceName 'Aplica os perfis de rede e proxy da Prefeitura.' | Out-Null
& sc.exe failure $serviceName reset= 86400 actions= restart/5000/restart/10000/restart/30000 | Out-Null

Write-Host 'Iniciando servico...'
Start-Service -Name $serviceName
Start-Sleep -Milliseconds 800
$service = Get-Service -Name $serviceName
if ($service.Status -ne 'Running') {
    throw 'O servico foi criado, mas nao iniciou. Verifique o Event Viewer e os logs em ' + $logDir
}

if (-not $NoShortcut) {
    Write-Host 'Criando atalhos...'
    $shell = New-Object -ComObject WScript.Shell
    $target = Join-Path $destDir 'AlternadorRedePMTP.exe'
    $desktop = [Environment]::GetFolderPath('Desktop')
    $startMenu = Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs'

    $desktopShortcut = $shell.CreateShortcut((Join-Path $desktop 'Alternador de Rede PMTP.lnk'))
    $desktopShortcut.TargetPath = $target
    $desktopShortcut.WorkingDirectory = $destDir
    $desktopShortcut.Description = 'Alternador de Rede PMTP'
    $desktopShortcut.Save()

    $menuShortcut = $shell.CreateShortcut((Join-Path $startMenu 'Alternador de Rede PMTP.lnk'))
    $menuShortcut.TargetPath = $target
    $menuShortcut.WorkingDirectory = $destDir
    $menuShortcut.Description = 'Alternador de Rede PMTP'
    $menuShortcut.Save()
}

Write-Host ''
Write-Host 'Instalacao concluida.'
Write-Host ('Aplicativo: ' + (Join-Path $destDir 'AlternadorRedePMTP.exe'))
Write-Host ('Config:     ' + $configPath)
Write-Host ('Logs:       ' + $logDir)
Write-Host ''
Write-Host 'Proximo passo: abra o aplicativo, clique em Configurar e informe IP, DNS e proxy da Prefeitura.'
