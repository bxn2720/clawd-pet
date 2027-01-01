# Builds Clawd.exe with the compiler that comes with Windows.
$ErrorActionPreference = 'Stop'
$net = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$out = Join-Path $PSScriptRoot 'Clawd.exe'
$options = @('/nologo', '/target:winexe', '/optimize+', '/codepage:65001', "/out:$out", "/lib:$net\WPF",
  '/r:PresentationCore.dll', '/r:PresentationFramework.dll', '/r:WindowsBase.dll', "/r:$net\System.Xaml.dll",
  '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', '/r:System.Web.Extensions.dll', '/r:System.Core.dll', '/r:System.Speech.dll', '/r:UIAutomationClient.dll', '/r:UIAutomationTypes.dll',
  "/r:$net\System.Runtime.dll", "/r:$net\System.Runtime.WindowsRuntime.dll", "/r:$net\System.Runtime.InteropServices.WindowsRuntime.dll",
  "/r:$env:WINDIR\System32\WinMetadata\Windows.Foundation.winmd", "/r:$env:WINDIR\System32\WinMetadata\Windows.Media.winmd",
  "/r:$env:WINDIR\System32\WinMetadata\Windows.Storage.winmd",
  "/r:$env:WINDIR\System32\WinMetadata\Windows.Globalization.winmd")
$sources = "$PSScriptRoot\Pet.cs", "$PSScriptRoot\Hobbies.cs", "$PSScriptRoot\Stage.cs", "$PSScriptRoot\Emotes.cs", "$PSScriptRoot\Friends.cs", "$PSScriptRoot\Wishes.cs", "$PSScriptRoot\Ledges.cs", "$PSScriptRoot\Facts.cs", "$PSScriptRoot\Steve.cs", "$PSScriptRoot\Studio.cs", "$PSScriptRoot\Pages.cs", "$PSScriptRoot\Clothes.cs", "$PSScriptRoot\App.cs", "$PSScriptRoot\Music.cs", "$PSScriptRoot\Sessions.cs", "$PSScriptRoot\Panel.cs", "$PSScriptRoot\Lang.cs", "$PSScriptRoot\Update.cs", "$PSScriptRoot\Voice.cs", "$PSScriptRoot\Call.cs", "$PSScriptRoot\Games.cs"
$ico = Join-Path $PSScriptRoot 'clawd.ico'
if (-not (Test-Path $ico)) {
  & "$net\csc.exe" @options $sources
  if ($LASTEXITCODE) { exit 1 }
  $png = Join-Path $PSScriptRoot 'clawd.png'
  Start-Process $out -ArgumentList '--icon', "`"$png`"" -Wait
  $bytes = [IO.File]::ReadAllBytes($png)
  $head = [byte[]](0,0,1,0,1,0,0,0,0,0,1,0,32,0) + [BitConverter]::GetBytes([int]$bytes.Length) + [BitConverter]::GetBytes(22)
  [IO.File]::WriteAllBytes($ico, [byte[]]($head + $bytes))
  Remove-Item $png
}
& "$net\csc.exe" @options "/win32icon:$ico" $sources
exit $LASTEXITCODE
