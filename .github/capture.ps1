param([string]$Executable)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Windows.Forms
[System.Windows.Forms.Application]::EnableVisualStyles()
$path = Join-Path $PWD "preview.png"
[Environment]::CurrentDirectory = Split-Path $Executable
$output = & $Executable
if ($LASTEXITCODE -or ($output -match "Would restart").Count -ne 2 -or !($output -match "restart limit")) { throw "Replay failed" }
$form = New-Object System.Windows.Forms.Form
$form.Text = "SA-MP Daemon - console output"
$form.ClientSize = [Drawing.Size]::new(550,270)
$log = New-Object System.Windows.Forms.Label
$log.Dock = "Fill"
$log.BackColor = [Drawing.Color]::Black
$log.ForeColor = [Drawing.Color]::White
$log.Font = [Drawing.Font]::new("Consolas",12)
$log.Padding = [System.Windows.Forms.Padding]::new(16)
$log.Text = $output -join [Environment]::NewLine
$form.Controls.Add($log)
$form.Show()
[System.Windows.Forms.Application]::DoEvents()
[System.Windows.Forms.Application]::DoEvents()
$bitmap = New-Object Drawing.Bitmap($form.Width,$form.Height)
$form.DrawToBitmap($bitmap,[Drawing.Rectangle]::new(0,0,$form.Width,$form.Height))
$bitmap.Save($path,[Drawing.Imaging.ImageFormat]::Png)
$bitmap.Dispose()
$form.Dispose()
