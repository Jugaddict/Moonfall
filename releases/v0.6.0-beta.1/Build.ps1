param(
 [Parameter(Mandatory)][string]$StockPak,
 [Parameter(Mandatory)][string]$Editor,
 [Parameter(Mandatory)][string]$Sdk,
 [Parameter(Mandatory)][string]$Toolchain,
 [Parameter(Mandatory)][string]$Output,
 [string]$Portrait="$PSScriptRoot/../../Akari.png"
)
$ErrorActionPreference='Stop'
$StockPak=(Resolve-Path -LiteralPath $StockPak).Path
$Portrait=(Resolve-Path -LiteralPath $Portrait).Path
$Editor=(Resolve-Path -LiteralPath $Editor).Path
$Sdk=(Resolve-Path -LiteralPath $Sdk).Path
$bin=(Resolve-Path -LiteralPath "$Toolchain/bin").Path
$cc="$bin/i686-w64-mingw32-clang++.exe"
$csc="$env:windir/Microsoft.NET/Framework/v4.0.30319/csc.exe"
if((Get-FileHash -LiteralPath $StockPak).Hash -ne '15A523E60FA7B1697353D7B214E9D1816E5CB14B507573469CE8CFA8AF763C8A'){
 throw 'Requires the supported, unmodified Peggle Nights archive.'
}
if(Test-Path -LiteralPath $Output){throw 'Choose a new output directory.'}
$out=(New-Item -ItemType Directory -Path $Output).FullName
Push-Location -LiteralPath $out
try {
 & $cc -static -std=c++20 "$PSScriptRoot/OrbitTest.cpp" -o OrbitTest.exe
 if($LASTEXITCODE){throw 'Test compile failed'}
 ./OrbitTest.exe
 if($LASTEXITCODE){throw 'Orbit test failed'}

 Add-Type -AssemblyName System.Drawing
 $dir=(New-Item -ItemType Directory -Path "$out/art").FullName
 $art=[Drawing.Image]::FromFile($Portrait)
 try {
  foreach($name in 'Akari','Akari_','AkariMASK_','AkariMASK2_','AkariEye','AkariEye_'){
   $b=[Drawing.Bitmap]::new(80,255)
   $g=[Drawing.Graphics]::FromImage($b)
   try {
    $g.Clear([Drawing.Color]::Black)
    if($name -notmatch 'Eye'){
     for($i=0;$i -lt 3;$i++){
      if($name -eq 'Akari'){$g.DrawImage($art,0,85*$i,80,80)}
      else{$g.FillEllipse([Drawing.Brushes]::White,0,85*$i,80,80)}
     }
    }
    if($name -eq 'Akari'){$b.Save("$dir/$name.jpg",[Drawing.Imaging.ImageFormat]::Jpeg)}
    else{$b.Save("$dir/$name.gif",[Drawing.Imaging.ImageFormat]::Gif)}
   } finally {$g.Dispose();$b.Dispose()}
  }
 } finally {$art.Dispose()}

 $cfg=Get-Content -Raw -LiteralPath "$PSScriptRoot/Orbit.cfg"
 [IO.File]::WriteAllText("$out/Orbit.cfg",$cfg.Replace("`r`n","`n"))
 Copy-Item "$Editor/*.dll" -Destination $out
 Copy-Item -LiteralPath "$Editor/peggleedit-cli.exe.config" -Destination "$out/OrbitBanner.exe.config"
 foreach($tool in 'OrbitPack','OrbitBanner'){
  Copy-Item -LiteralPath "$PSScriptRoot/$tool.cs" -Destination $out
  & $csc /nologo "/out:$tool.exe" /r:IntelOrca.PeggleEdit.Tools.dll "$tool.cs"
  if($LASTEXITCODE){throw "$tool compile failed"}
 }
 ./OrbitPack.exe $StockPak $dir "$out/orbit.pak"
 if($LASTEXITCODE){throw 'Roster build failed'}
 ./OrbitBanner.exe "$out/orbit.pak" "$out/main.pak"
 if($LASTEXITCODE){throw 'Banner build failed'}
 $hash=(Get-FileHash -LiteralPath "$out/main.pak").Hash
 ([regex]::Matches($hash,'..') | ForEach-Object {'0x'+$_.Value}) -join ',' | Set-Content -Encoding ascii PackDigest.inc
 $m="$Sdk/deps/minhook"
 & "$bin/i686-w64-mingw32-clang.exe" -c "-I$m/include" "$m/src/hook.c" "$m/src/buffer.c" "$m/src/trampoline.c" "$m/src/hde/hde32.c"
 if($LASTEXITCODE){throw 'MinHook compile failed'}
 & $cc -std=c++20 -static -shared "-I$m/include" "-I$Sdk/src/haggle" "-I$out" "$PSScriptRoot/LunarOrbit.cpp" hook.o buffer.o trampoline.o hde32.o -lbcrypt -o LunarOrbit.dll
 if($LASTEXITCODE){throw 'Lunar Orbit compile failed'}
 Get-FileHash main.pak,LunarOrbit.dll | Format-List
} finally {Pop-Location}
