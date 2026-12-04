param(
    [switch]$Clean
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$bin = Join-Path $root 'bin'
$src = Join-Path $root 'src'

$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (-not (Test-Path (Join-Path $framework 'csc.exe'))) {
    $framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
}
$csc = Join-Path $framework 'csc.exe'
if (-not (Test-Path $csc)) {
    throw 'Compilador csc.exe do .NET Framework nao encontrado.'
}

if ($Clean -and (Test-Path $bin)) {
    Remove-Item $bin -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $bin | Out-Null

$sharedFiles = @(
    (Join-Path $src 'Shared\AppConfig.cs'),
    (Join-Path $src 'Shared\JsonHelper.cs'),
    (Join-Path $src 'Shared\Protocol.cs'),
    (Join-Path $src 'Shared\Logger.cs'),
    (Join-Path $src 'Shared\NetworkInfo.cs')
)

$serviceFiles = @(
    (Join-Path $src 'Service\AdapterSelector.cs'),
    (Join-Path $src 'Service\WinHttpProxy.cs'),
    (Join-Path $src 'Service\NetworkApplier.cs'),
    (Join-Path $src 'Service\StateStore.cs'),
    (Join-Path $src 'Service\StatusProvider.cs'),
    (Join-Path $src 'Service\ShortcutHelper.cs'),
    (Join-Path $src 'Service\PipeServer.cs'),
    (Join-Path $src 'Service\ServiceHost.cs'),
    (Join-Path $src 'Service\Program.cs'),
    (Join-Path $src 'Service\AssemblyInfo.cs')
)

$uiFiles = @(
    (Join-Path $src 'UI\Theme.cs'),
    (Join-Path $src 'UI\Branding.cs'),
    (Join-Path $src 'UI\Controls\UiGeometry.cs'),
    (Join-Path $src 'UI\Controls\AppIcons.cs'),
    (Join-Path $src 'UI\Controls\ModernCard.cs'),
    (Join-Path $src 'UI\Controls\ModernButton.cs'),
    (Join-Path $src 'UI\Controls\StatusBadge.cs'),
    (Join-Path $src 'UI\Controls\SectionPanel.cs'),
    (Join-Path $src 'UI\Controls\ModernTextBox.cs'),
    (Join-Path $src 'UI\Controls\ModernComboBox.cs'),
    (Join-Path $src 'UI\Controls\BusyIndicator.cs'),
    (Join-Path $src 'UI\Controls\AppHeader.cs'),
    (Join-Path $src 'UI\Controls\ProfileTabButton.cs'),
    (Join-Path $src 'UI\ProfileCard.cs'),
    (Join-Path $src 'UI\ServiceClient.cs'),
    (Join-Path $src 'UI\UpdateChecker.cs'),
    (Join-Path $src 'UI\ProxyLoginForm.cs'),
    (Join-Path $src 'UI\ProxyManager.cs'),
    (Join-Path $src 'UI\FirefoxPolicy.cs'),
    (Join-Path $src 'UI\ProfileEditor.cs'),
    (Join-Path $src 'UI\AdminForm.cs'),
    (Join-Path $src 'UI\MainForm.cs'),
    (Join-Path $src 'UI\Program.cs'),
    (Join-Path $src 'UI\AssemblyInfo.cs')
)

$commonRefs = @(
    'System.dll',
    'System.Core.dll',
    'System.Security.dll',
    'System.Web.Extensions.dll',
    'System.Web.dll',
    'System.Management.dll'
)

function Invoke-Csc {
    param(
        [string]$Target,
        [string]$OutFile,
        [string[]]$References,
        [string[]]$Sources,
        [string]$Manifest,
        [string]$Resource,
        [string]$Icon
    )

    $arguments = @('/nologo', "/target:$Target", "/out:$OutFile", '/optimize+', '/debug-', '/platform:anycpu', '/codepage:65001')
    foreach ($reference in $References) {
        $arguments += "/reference:$(Join-Path $framework $reference)"
    }
    if ($Manifest) {
        $arguments += "/win32manifest:$Manifest"
    }
    if ($Resource) {
        $arguments += "/resource:$Resource"
    }
    if ($Icon) {
        $arguments += "/win32icon:$Icon"
    }
    $arguments += $Sources

    & $csc $arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Falha ao compilar $OutFile"
    }
}

Write-Host 'Compilando servico...'
$icon = Join-Path $src 'UI\assets\brasao.ico'
$brasao = Join-Path $src 'UI\assets\brasao.png'

Invoke-Csc -Target 'exe' -OutFile (Join-Path $bin 'AlternadorRedePMTP.Service.exe') `
    -References ($commonRefs + @('System.ServiceProcess.dll')) `
    -Sources ($sharedFiles + $serviceFiles) `
    -Icon $icon

Write-Host 'Compilando interface...'
Invoke-Csc -Target 'winexe' -OutFile (Join-Path $bin 'AlternadorRedePMTP.exe') `
    -References ($commonRefs + @('System.Drawing.dll', 'System.Windows.Forms.dll')) `
    -Sources ($sharedFiles + $uiFiles) `
    -Manifest (Join-Path $src 'UI\app.manifest') `
    -Resource ($brasao + ',AlternadorRedePMTP.brasao.png') `
    -Icon $icon

Copy-Item (Join-Path $root 'config.exemplo.json') $bin -Force
Copy-Item (Join-Path $root 'src\UI\assets\brasao.ico') $bin -Force
Copy-Item (Join-Path $root 'Instalar.ps1') $bin -Force
Copy-Item (Join-Path $root 'Desinstalar.ps1') $bin -Force
Copy-Item (Join-Path $root 'README.md') $bin -Force

$docs = Join-Path $root 'docs'
if (Test-Path $docs) {
    Copy-Item $docs $bin -Recurse -Force
}

$zip = Join-Path $root 'AlternadorRedePMTP.zip'
if (Test-Path $zip) {
    Remove-Item $zip -Force
}
Compress-Archive -Path (Join-Path $bin '*') -DestinationPath $zip -Force

Write-Host ''
Write-Host 'Build concluido:'
Write-Host ('  ' + (Join-Path $bin 'AlternadorRedePMTP.exe'))
Write-Host ('  ' + (Join-Path $bin 'AlternadorRedePMTP.Service.exe'))
Write-Host ('  ' + $zip)
