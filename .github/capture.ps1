param([string]$Executable)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Windows.Forms
[System.Windows.Forms.Application]::EnableVisualStyles()
$path = Join-Path $PWD "preview.png"
[Environment]::CurrentDirectory = Split-Path $Executable
$assembly = [Reflection.Assembly]::LoadFrom($Executable)
$form = $assembly.CreateInstance("RegExpert.frmMain")
$form.Show()
[System.Windows.Forms.Application]::DoEvents()
$form.Controls.Find("txtRegex",$true)[0].Text = "(?<word>archive) (\d+)"
$form.Controls.Find("rtbTest",$true)[0].Text = "archive 2011, archive 2013, archive 2014"
$form.Controls.Find("txtRegex",$true)[0].Text = "(archive) (\d+)"
$form.Controls.Find("treeMatches",$true)[0].ExpandAll()
[System.Windows.Forms.Application]::DoEvents()
$bitmap = New-Object Drawing.Bitmap($form.Width,$form.Height)
$form.DrawToBitmap($bitmap,[Drawing.Rectangle]::new(0,0,$form.Width,$form.Height))
$bitmap.Save($path,[Drawing.Imaging.ImageFormat]::Png)
$bitmap.Dispose()
$form.Dispose()
