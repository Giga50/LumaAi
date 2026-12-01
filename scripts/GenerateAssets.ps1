$ErrorActionPreference = "Stop"

Add-Type -AssemblyName System.Drawing

$dir = Join-Path $PSScriptRoot "..\LumaAI\Assets"
New-Item -ItemType Directory -Force -Path $dir | Out-Null

function New-LumaImage($name, $width, $height) {
    $bmp = New-Object System.Drawing.Bitmap($width, $height)
    $g = [System.Drawing.Graphics]::FromImage($bmp)

    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([System.Drawing.Color]::FromArgb(16, 17, 22))

    $size = [Math]::Min($width, $height) * 0.65
    $x = ($width - $size) / 2
    $y = ($height - $size) / 2

    $brush = New-Object System.Drawing.SolidBrush(
        [System.Drawing.Color]::FromArgb(121, 101, 237)
    )

    $g.FillEllipse($brush, $x, $y, $size, $size)

    $fontSize = [Math]::Max(10, $size * 0.55)

    $font = New-Object System.Drawing.Font(
        "Arial",
        $fontSize,
        [System.Drawing.FontStyle]::Bold
    )

    $white = New-Object System.Drawing.SolidBrush(
        [System.Drawing.Color]::White
    )

    $format = New-Object System.Drawing.StringFormat
    $format.Alignment = [System.Drawing.StringAlignment]::Center
    $format.LineAlignment = [System.Drawing.StringAlignment]::Center

    $rect = New-Object System.Drawing.RectangleF(
        0, 0, $width, $height
    )

    $g.DrawString("L", $font, $white, $rect, $format)

    $path = Join-Path $dir $name
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)

    $format.Dispose()
    $white.Dispose()
    $font.Dispose()
    $brush.Dispose()
    $g.Dispose()
    $bmp.Dispose()
}

New-LumaImage "Square44x44Logo.png" 44 44
New-LumaImage "Square71x71Logo.png" 71 71
New-LumaImage "Square150x150Logo.png" 150 150
New-LumaImage "Wide310x150Logo.png" 310 150
New-LumaImage "StoreLogo.png" 50 50
New-LumaImage "SplashScreen.png" 620 300

Write-Host "LumaAI assets generated"
