param(
    [Parameter(Mandatory)][string]$OutPath,
    [int]$Size = 256
)

# Draws the PutridParrot.FuzzyLogic icon: three overlapping fuzzy membership
# functions (left shoulder, triangle, right shoulder) on a rounded square.
# Regenerate the package icon with:
#   ./assets/make-icon.ps1 -OutPath ./assets/icon.png -Size 256
Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'

$s = $Size / 256.0   # all coordinates below are designed on a 256 grid
function P([double]$x, [double]$y) { New-Object System.Drawing.PointF ([float]($x * $s)), ([float]($y * $s)) }
function C([string]$hex, [int]$alpha = 255) {
    $c = [System.Drawing.ColorTranslator]::FromHtml($hex)
    [System.Drawing.Color]::FromArgb($alpha, $c)
}

$bmp = New-Object System.Drawing.Bitmap $Size, $Size, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g.Clear([System.Drawing.Color]::Transparent)

# Rounded square background with a diagonal gradient
$radius = 44 * $s
$rect = New-Object System.Drawing.RectangleF 0, 0, $Size, $Size
$bg = New-Object System.Drawing.Drawing2D.GraphicsPath
$d = $radius * 2
$bg.AddArc(0, 0, $d, $d, 180, 90)
$bg.AddArc($Size - $d, 0, $d, $d, 270, 90)
$bg.AddArc($Size - $d, $Size - $d, $d, $d, 0, 90)
$bg.AddArc(0, $Size - $d, $d, $d, 90, 90)
$bg.CloseFigure()
$bgBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush $rect, (C '#1E1B4B'), (C '#0E7490'), 45.0
$g.FillPath($bgBrush, $bg)

# Plot area: membership 1 at y=72, 0 at y=192
$top = 72; $base = 192; $left = 34; $right = 222

# Faint guide lines for membership 0 and 1
$guide = New-Object System.Drawing.Pen (C '#FFFFFF' 40), ([float](2 * $s))
$guide.DashStyle = [System.Drawing.Drawing2D.DashStyle]::Dash
$g.DrawLine($guide, (P $left $top), (P $right $top))
$axis = New-Object System.Drawing.Pen (C '#FFFFFF' 150), ([float](4 * $s))
$axis.StartCap = $axis.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$g.DrawLine($axis, (P $left $base), (P $right $base))

# The three sets: fill (translucent, so overlaps blend) then outline
$sets = @(
    @{ Color = '#FBBF24'; Points = @((P $left $base), (P $left $top), (P 82 $top), (P 136 $base)) },     # Low  (left shoulder)
    @{ Color = '#F472B6'; Points = @((P 80 $base), (P 128 $top), (P 176 $base)) },                       # Mid  (triangle)
    @{ Color = '#5EEAD4'; Points = @((P 120 $base), (P 174 $top), (P $right $top), (P $right $base)) }   # High (right shoulder)
)

foreach ($set in $sets) {
    $fill = New-Object System.Drawing.SolidBrush (C $set.Color 70)
    $g.FillPolygon($fill, [System.Drawing.PointF[]]$set.Points)
    $fill.Dispose()
}
foreach ($set in $sets) {
    $pen = New-Object System.Drawing.Pen (C $set.Color), ([float](7 * $s))
    $pen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
    $pen.StartCap = $pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    # outline only the curve, not the base or the outer vertical edges
    $pts = [System.Drawing.PointF[]]$set.Points
    if ($set.Points.Count -eq 4 -and $set.Points[0].X -eq $set.Points[1].X) { $pts = $pts[1..3] }        # left shoulder
    elseif ($set.Points.Count -eq 4) { $pts = $pts[0..2] }                                                # right shoulder
    $g.DrawLines($pen, $pts)
    $pen.Dispose()
}

$g.Dispose()
$dir = Split-Path $OutPath -Parent
if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }
$bmp.Save($OutPath, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
"{0} ({1}x{1}, {2:N1} KB)" -f $OutPath, $Size, ((Get-Item $OutPath).Length / 1KB)
