param([string]$Bundle)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if (!$Bundle) {
    $Bundle=Join-Path $env:TEMP ("delugemu-"+[guid]::NewGuid()+".zip")
    Invoke-WebRequest -UseBasicParsing 'https://github.com/SynthstromAudible/delugemu/releases/download/v0.5.7/DelugEmu-windows-x86_64.zip' -OutFile $Bundle
}
if ((Get-FileHash -LiteralPath $Bundle).Hash -ne '1EEDFEFDA1CE0E8D112D4F61C5DA83B4F1171DFD28510F2C63D361AD27BADA46') {throw 'Expected the original DelugEmu v0.5.7 Windows x86_64 ZIP. Check the release and hash.'}
$out=Join-Path $PSScriptRoot ('out\'+[guid]::NewGuid())
New-Item -ItemType Directory -Path "$out\deluge" -Force | Out-Null
Expand-Archive -LiteralPath $Bundle -DestinationPath $out
Move-Item -LiteralPath "$out\DelugEmu-windows-x86_64" -Destination "$out\deluge\engine"
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ "/out:$out\deluge\deluge.exe" Deluge.cs Panel.cs
if ($LASTEXITCODE) {throw 'C# compilation failed'}
Copy-Item README.md "$out\deluge"
Copy-Item "$out\deluge\engine\LICENSE" "$out\deluge"
Compress-Archive -Path "$out\deluge" -DestinationPath "$PSScriptRoot\deluge-Windows-x64.zip" -Force
Write-Output "$out\deluge"
