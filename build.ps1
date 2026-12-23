param([string]$Makensis = "${env:ProgramFiles(x86)}\NSIS\makensis.exe")
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    if (!(Test-Path $Makensis)) { $Makensis = (Get-Command makensis.exe -ErrorAction Stop).Source }
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    $fw = Split-Path $csc
    $refs = 'System','System.Core','System.Drawing','System.Windows.Forms' | ForEach-Object { '/r:' + (Join-Path $fw "$_.dll") }
    # The source uses modern C# syntax, so use Roslyn in an installed .NET SDK.
    $sdk = (dotnet --list-sdks | Select-Object -Last 1)
    if ($sdk -notmatch '^([^ ]+) \[(.+)\]$') { throw 'Instale o .NET SDK 8 ou superior.' }
    $roslyn = Join-Path (Join-Path $Matches[2] $Matches[1]) 'Roslyn\bincore\csc.dll'
    & dotnet $roslyn /nologo /nostdlib+ /langversion:12 /platform:x64 /target:winexe /optimize+ /codepage:65001 /win32icon:app.ico /out:BaixadorDeVideos.exe ("/r:" + (Join-Path $fw 'mscorlib.dll')) @refs MainForm.cs DownloadRules.cs AssemblyInfo.cs
    if ($LASTEXITCODE -ne 0) { throw 'Compilação falhou.' }
    & $Makensis /V3 instalador.nsi
    if ($LASTEXITCODE -ne 0) { throw 'Instalador falhou.' }
} finally { Pop-Location }
