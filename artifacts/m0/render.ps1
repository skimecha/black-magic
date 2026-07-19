# Renders the M0 determinism proof as an SVG: two harness runs' tick-by-tick
# SHA-256 state hashes as color ribbons (color = first 6 hex chars of each
# hash), with a match row underneath. Identical ribbons = identical sims.
#
#   .\render.ps1        # reads run1.hashes.txt / run2.hashes.txt, writes m0-determinism.svg

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

function Read-Hashes([string]$path) {
    Get-Content $path | Where-Object { $_ -match "`t" } | ForEach-Object { ($_ -split "`t")[1] }
}

$run1 = @(Read-Hashes 'run1.hashes.txt')
$run2 = @(Read-Hashes 'run2.hashes.txt')
$n = $run1.Count
$matches = 0
for ($i = 0; $i -lt $n; $i++) { if ($run1[$i] -eq $run2[$i]) { $matches++ } }

$stripeW = 2
$left = 46
$ribbonW = $n * $stripeW
$width = $left + $ribbonW + 46
$sb = New-Object System.Text.StringBuilder

[void]$sb.AppendLine("<svg xmlns=""http://www.w3.org/2000/svg"" width=""$width"" height=""430"" viewBox=""0 0 $width 430"" font-family=""'Segoe UI', system-ui, sans-serif"">")
[void]$sb.AppendLine("<rect width=""$width"" height=""430"" fill=""#0d1117""/>")
[void]$sb.AppendLine("<text x=""$left"" y=""40"" fill=""#e6edf3"" font-size=""22"" font-weight=""600"">M0 determinism harness — two independent runs, hashed every tick</text>")
[void]$sb.AppendLine("<text x=""$left"" y=""64"" fill=""#8b949e"" font-size=""14"">canonical scenario, seed 42, 600 ticks - SHA-256 over the full serialized sim state - color = leading bits of each tick's hash</text>")

foreach ($run in @(@{y = 96; label = 'RUN 1'; hashes = $run1 }, @{y = 186; label = 'RUN 2'; hashes = $run2 })) {
    $y = $run.y
    [void]$sb.AppendLine("<text x=""$left"" y=""$($y - 8)"" fill=""#8b949e"" font-size=""12"" letter-spacing=""1"">$($run.label) — separate process</text>")
    for ($i = 0; $i -lt $n; $i++) {
        $color = $run.hashes[$i].Substring(0, 6)
        $x = $left + $i * $stripeW
        [void]$sb.AppendLine("<rect x=""$x"" y=""$y"" width=""$stripeW"" height=""64"" fill=""#$color""/>")
    }
}

[void]$sb.AppendLine("<text x=""$left"" y=""284"" fill=""#8b949e"" font-size=""12"" letter-spacing=""1"">TICK-BY-TICK COMPARISON</text>")
for ($i = 0; $i -lt $n; $i++) {
    $x = $left + $i * $stripeW
    if ($run1[$i] -eq $run2[$i]) { $color = '3fb950' } else { $color = 'f85149' }
    [void]$sb.AppendLine("<rect x=""$x"" y=""292"" width=""$stripeW"" height=""14"" fill=""#$color""/>")
}

$axisY = 322
foreach ($t in @(0, 100, 200, 300, 400, 500, 600)) {
    $x = $left + $t * $stripeW
    [void]$sb.AppendLine("<text x=""$x"" y=""$axisY"" fill=""#484f58"" font-size=""11"" text-anchor=""middle"">$t</text>")
}

if ($matches -eq $n) { $verdict = "IDENTICAL — $matches / $n tick hashes match exactly"; $vcolor = '#3fb950' }
else { $verdict = "DIVERGED — only $matches / $n tick hashes match"; $vcolor = '#f85149' }
[void]$sb.AppendLine("<text x=""$left"" y=""360"" fill=""$vcolor"" font-size=""20"" font-weight=""700"">$verdict</text>")
[void]$sb.AppendLine("<text x=""$left"" y=""388"" fill=""#8b949e"" font-size=""13"" font-family=""Consolas, monospace"">tick 0    $($run1[0])</text>")
[void]$sb.AppendLine("<text x=""$left"" y=""408"" fill=""#8b949e"" font-size=""13"" font-family=""Consolas, monospace"">tick 600  $($run1[$n - 1])</text>")
[void]$sb.AppendLine('</svg>')

[System.IO.File]::WriteAllText((Join-Path $PSScriptRoot 'm0-determinism.svg'), $sb.ToString(), (New-Object System.Text.UTF8Encoding $false))
Write-Output "wrote m0-determinism.svg ($n ticks, $matches matching)"
