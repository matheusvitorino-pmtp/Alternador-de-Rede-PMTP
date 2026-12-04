param(
    [switch]$Clean
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$bin = Join-Path $root 'bin'
$installer = Join-Path $root 'installer'
$obj = Join-Path $root 'obj\msi'
$dist = Join-Path $root 'dist'
$wix = Join-Path $root 'tools\wix314'
$candle = Join-Path $wix 'candle.exe'
$light = Join-Path $wix 'light.exe'

if (-not (Test-Path $candle)) {
    $tools = Split-Path -Parent $wix
    $wixZip = Join-Path $tools 'wix314-binaries.zip'
    New-Item -ItemType Directory -Force -Path $tools | Out-Null

    if (-not (Test-Path $wixZip)) {
        Write-Host 'Baixando WiX Toolset 3.14...'
        & curl.exe -L --fail --retry 2 -o $wixZip 'https://github.com/wixtoolset/wix3/releases/download/wix3141rtm/wix314-binaries.zip'
        if ($LASTEXITCODE -ne 0) {
            throw 'Falha ao baixar o WiX Toolset 3.14.'
        }
    }

    Write-Host 'Extraindo WiX Toolset 3.14...'
    if (Test-Path $wix) {
        Remove-Item $wix -Recurse -Force
    }
    Expand-Archive -Path $wixZip -DestinationPath $wix -Force
}

if (-not (Test-Path $candle)) {
    throw 'WiX Toolset 3.14 nao encontrado em tools\wix314.'
}
if (-not (Test-Path (Join-Path $bin 'AlternadorRedePMTP.exe'))) {
    throw 'Compile o aplicativo primeiro: powershell -ExecutionPolicy Bypass -File .\build.ps1'
}

if ($Clean -and (Test-Path $obj)) {
    Remove-Item $obj -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $obj, $dist | Out-Null

$productVersion = '1.1.0'
$productVersion4 = '1.1.0.0'
$wixobj = Join-Path $obj 'Product.wixobj'
$msi = Join-Path $dist ('AlternadorRedePMTP-' + $productVersion + '.msi')

Write-Host 'Compilando definicao do MSI...'
$candleArgs = @(
    '-nologo',
    '-ext', 'WixUtilExtension',
    '-ext', 'WixUIExtension',
    "-dSourceDir=$bin",
    "-dProductVersion4=$productVersion4",
    '-out', $wixobj,
    (Join-Path $installer 'Product.wxs')
)
& $candle $candleArgs
if ($LASTEXITCODE -ne 0) {
    throw 'Falha no candle.exe'
}

Write-Host 'Linkando MSI...'
$lightArgs = @(
    '-nologo',
    '-ext', 'WixUtilExtension',
    '-ext', 'WixUIExtension',
    '-cultures:pt-BR',
    '-out', $msi,
    $wixobj
)
& $light $lightArgs
if ($LASTEXITCODE -ne 0) {
    Write-Host 'Cultura pt-BR indisponivel; gerando MSI com a cultura padrao...'
    if (Test-Path $msi) { Remove-Item $msi -Force }
    $lightArgs = @(
        '-nologo',
        '-ext', 'WixUtilExtension',
        '-ext', 'WixUIExtension',
        '-out', $msi,
        $wixobj
    )
    & $light $lightArgs
    if ($LASTEXITCODE -ne 0) {
        throw 'Falha no light.exe'
    }
}

$hash = Get-FileHash $msi -Algorithm SHA256
$hashLine = $hash.Hash + '  ' + (Split-Path -Leaf $msi)
$hashFile = Join-Path $dist 'SHA256-MSI.txt'
$hashLine | Set-Content $hashFile -Encoding ASCII

$manifest = [ordered]@{
    Version = $productVersion
    Url = 'https://raw.githubusercontent.com/matheusvitorino-pmtp/Alternador-de-Rede-PMTP/main/dist/AlternadorRedePMTP-' + $productVersion + '.msi?v=' + $hash.Hash.ToLowerInvariant()
    Sha256 = $hash.Hash.ToLowerInvariant()
    Notes = 'Redesign visual da interface e melhorias de usabilidade.'
}
$manifestJson = $manifest | ConvertTo-Json
[System.IO.File]::WriteAllText(
    (Join-Path $root 'version.json'),
    $manifestJson,
    (New-Object System.Text.UTF8Encoding($false)))

Write-Host ''
Write-Host 'MSI gerado:'
Write-Host ('  ' + $msi)
Write-Host ('  ' + $hashFile)
Write-Host ('  ' + $hashLine)
