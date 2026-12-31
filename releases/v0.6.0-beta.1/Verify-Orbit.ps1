param([string]$Log='C:\Program Files (x86)\Steam\steamapps\common\Peggle Nights\mods\LunarOrbit.log')
$ErrorActionPreference='Stop'
$lines=Get-Content -LiteralPath $Log
$session=($lines -join "`n") -split '(?m)^\d+ ready ' | Select-Object -Last 1
$session
if($session -notmatch '(?s)turn power=0 gravity=0\.0500000.*?resolved power=8 gravity=0\.0500000\s+\d+ trigger power=0 gravity=0\.0500000\s+\d+ orbit-start power=8 gravity=0\.0240000\s+\d+ split-dispatched power=3 gravity=0\.0240000\s+\d+ orbit-end power=0 gravity=0\.0500000\s+\d+ turn power=0 gravity=0\.0500000'){throw 'Missing completed green-to-next-turn sequence'}
if($session -match 'turn power=0 gravity=0\.0240000'){throw 'Low gravity leaked into next turn'}
'PASS Lunar Orbit live trigger, split and next-turn restoration'
