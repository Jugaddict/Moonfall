$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$compiler=Join-Path (& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -property installationPath) 'MSBuild\Current\Bin\Roslyn\csc.exe'
Copy-Item Notices.txt Moonfall-Notices.txt -Force
Compress-Archive -Path Moonfall.pak,Moonfall.dll,Haggle.exe,Moonfall-Notices.txt,version.txt,Changes.txt -DestinationPath Moonfall.zip -Force
@((Get-Content version.txt -Raw).Trim(),(Get-FileHash Moonfall.zip).Hash) | Set-Content -Encoding ascii latest.txt
$flags='/nologo','/r:System.IO.Compression.dll','/resource:Moonfall.zip,pack','/resource:Akari.png,art','Launcher.cs'
& $compiler /out:Verify.exe /define:VERIFY Integration.cs @flags
if($LASTEXITCODE){throw 'compile'}
.\Verify.exe --test
if($LASTEXITCODE){throw "verification $LASTEXITCODE"}
.\Verify.exe --integration
if($LASTEXITCODE){throw "integration failed"}
& $compiler /target:winexe /out:Moonfall.exe @flags
if($LASTEXITCODE){throw 'launcher'}

