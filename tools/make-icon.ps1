param(
    [string]$Source = (Join-Path $PSScriptRoot '..\src\UI\assets\brasao.png'),
    [string]$Destination = (Join-Path $PSScriptRoot '..\src\UI\assets\brasao.ico')
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class IconNative
{
    [DllImport("user32.dll")]
    public static extern bool DestroyIcon(IntPtr hIcon);
}
'@

$sourceImage = [System.Drawing.Image]::FromFile((Resolve-Path $Source))
$bitmap = New-Object System.Drawing.Bitmap(64, 64, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)

try {
    $graphics.Clear([System.Drawing.Color]::Transparent)
    $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
    $graphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $graphics.DrawImage($sourceImage, 0, 0, 64, 64)
}
finally {
    $graphics.Dispose()
    $sourceImage.Dispose()
}

$handle = $bitmap.GetHicon()
try {
    $icon = [System.Drawing.Icon]::FromHandle($handle)
    try {
        $stream = [System.IO.File]::Create((Join-Path (Resolve-Path (Split-Path -Parent $Destination)) (Split-Path -Leaf $Destination)))
        try {
            $icon.Save($stream)
        }
        finally {
            $stream.Dispose()
        }
    }
    finally {
        $icon.Dispose()
    }
}
finally {
    [IconNative]::DestroyIcon($handle) | Out-Null
    $bitmap.Dispose()
}

Write-Host ('Icone gerado: ' + (Resolve-Path $Destination))
