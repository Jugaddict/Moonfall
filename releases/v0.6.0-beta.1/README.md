# Moonfall v0.6.0-beta.1 · Akari and Lunar Orbit

Akari is a separate twelfth character in five Moonfall Challenges for Steam Peggle Nights 1.0 on Windows. Choose **Challenge → Moonfall → Akari - First Light** or **Akari - Your Choice** for the level picker. The Quick Play grid still has eleven masters.

Hit green to split the ball. Both balls use 48% gravity until the shot ends. Akari has her own Lunar Orbit banner. Marina keeps Electrobolt.

## Build locally

This source beta is separate from the 0.4.1 launcher. Use a clean copy of your own original main.pak. Keep the build folder private because it will contain game data. The script checks the archive, runs the gravity tests, builds the pack and compiles a matching 32-bit plugin. It leaves the game installation alone.

Use PowerShell on Windows with .NET Framework 4.x, Arial Black, PeggleEdit 5.2.0 (folder containing peggleedit-cli.exe.config and its DLLs), LLVM-MinGW (tested with 20261215 UCRT x86_64), and [Haggle source](https://github.com/PeggleCommunity/haggle/tree/9faa03966deb167b191d7e869953dd1836a7d6cf) with deps/minhook initialized at 4a455528f61b5a375b1f9d44e7d296d47f18bb18. Keep [Akari.png](../../Akari.png) at the repository root. See [notices](../../Notices.txt).

From this directory, substitute your paths and use a new output directory.

```powershell
.\Build.ps1 -StockPak C:\Backup\main.pak -Editor C:\Tools\PeggleEdit -Sdk C:\Dev\haggle -Toolchain C:\Tools\llvm-mingw -Output C:\Build\Orbit
```

## Test and restore

1. Close Nights and back up the original archive, mods and profile. Use a separate test profile and a working Haggle installation for Nights 1.0. Initial Haggle setup can close the game and PopCap helper and move the runtime to mods/cache.bin.
2. Disable the old guest plugin and other gameplay mods. Use only the new main.pak in the Nights folder and LunarOrbit.dll in its mods folder from the same build. The banner check uses the exact local archive digest.
3. Start Haggle.exe from the Nights folder. Check mods/LunarOrbit.log for ready and banner-12. Steam alone skips the power plugin. Play First Light, hit green and wait for the next turn. Run `.\Verify-Orbit.ps1 -Log 'C:\Games\Peggle Nights\mods\LunarOrbit.log'` with your actual log path.
4. To undo, close the game, remove LunarOrbit.dll and restore the original archive and previous mods before using the regular profile.

## Verification and limits

Live testing covered First Light, the split, gravity changing from 0.050 to 0.024 and back, and Akari's banner. Marina's Electrobolt was checked through Steam Quick Play with the updated archive because Haggle showed a registration lock for later masters. The build compares both banner states for all eleven original characters. Other modes, versions and combinations with other mods remain untested. The plugin uses Nights 1.0 addresses and reserves ShotExtender for Akari.
