# Moonfall · Peggle Nights for Windows

## [v0.6.0-beta.1 · Akari and Lunar Orbit](releases/v0.6.0-beta.1/)

This source beta adds Akari as a twelfth character through five Challenges. Green splits the ball and lowers gravity for one shot. Akari has a separate Lunar Orbit banner and Marina keeps Electrobolt. Follow the linked build instructions to try it.

## Earlier launcher · 0.4.1

[Download Moonfall.exe](https://raw.githubusercontent.com/Jugaddict/Moonfall/main/Moonfall.exe) · **Experimental 0.4.1** · Unofficial, unsigned, no game files included. Requires your own Steam copy of Peggle Nights. Gameplay has not yet been verified in the live game.

## Moonfall Shrine

Close the game, choose **Install map only**, then **Play map**. Look for Moonfall in Quick Play's extra level packs. The 97-peg board uses an original shrine illustration and two rings of lanterns.

![Moonfall Shrine](Shrine.png)

## Akari · Lunar Echo

Choose **Install Akari (beta)** instead for the board and optional Haggle integration. Use a separate profile and play solo Quick Play only. Start Nights in Steam first, wait at the menu, then choose **Play as Akari**. First-time Haggle setup closes the game and PopCap helper and moves the runtime into mods/cache.bin. Close any other PopCap game first. If setup restarts the loader, use F8 to verify the selection.

Pick a native master as the visual host. F8 in the foreground opens an additional choice between Akari and the standard powers. Akari is a guest selection. She has no permanent tile in the native grid, no native portrait and no separate save record. Her green trigger splits the ball and queues a guide for the next turn. Two triggers in one turn grant one guide. This uses Haggle's power dispatch and may affect other scripted powers. Avoid Adventure, Challenges, Duel, replays and other gameplay mods. If F8 does nothing, close Haggle and use Steam. The launcher refuses an unrecognized Steam executable for character installation.

<img src="Akari.png" width="300" alt="Akari">

## Maintenance

If your copy displays Retry updates, download the current launcher from the link at the top. It uses TLS 1.2 for GitHub. Older launcher executables require that one manual replacement. No reinstall of the map is necessary.

Updates check latest.txt on this repository and compare the archive against its SHA-256 before offering installation. This checks consistency, not independent publisher identity. Source and feed share a trust boundary. Review the release before installing. Updates cover the content and native components. Download a new launcher separately for launcher changes. Roll back restores the previous package with the current mode. Repair restores missing managed files. Conflicting files are left alone. Uninstall removes managed components and leaves other mods, saves, empty folders and any third-party runtime cache in place. **Vanilla** parks the Moonfall map outside the level pack directory and opens Nights through Steam. **Play map** or **Play as Akari** restores it. This only controls Moonfall, leaving third-party mods untouched.

## Rebuild

Use Visual Studio with x86 C++ tools and .NET Framework Roslyn. Clone [Haggle](https://github.com/PeggleCommunity/haggle) at 9faa03966deb167b191d7e869953dd1836a7d6cf into sibling sdk, with MinHook submodule 4a455528f61b5a375b1f9d44e7d296d47f18bb18. Clone [Haggle loader](https://github.com/PeggleCommunity/haggle-mod-loader) at 4cf0e2513f3ff7105f76ce3040430a282747b160 into sibling loader. See Notices.txt for licenses. The plugin uses the Nights SDK conventions directly and statically links MinHook. Do not load haggle-sdk.dll alongside it. The upstream loader uses legacy executable memory settings. It is optional and only installed in character mode.

Compile Board.cs with Roslyn referencing IntelOrca.PeggleEdit.Tools.dll from [PeggleEdit 5.2.0](https://github.com/IntelOrca/PeggleEdit/releases/tag/v5.2.0), placing Board.exe alongside the editor tools. Run it from the Moonfall directory. In an x86 developer prompt run Native.cmd, then run Package.ps1 from PowerShell. Increment version.txt and update Changes.txt before packaging a new build. Publish the generated Moonfall.zip, latest.txt, Moonfall.exe and updated source together on main.

Verified offline against PeggleEdit, native ability state tests and an isolated installer test. The installer tests also cover a failed write, externally modified maps and vanilla switching. Run Verify.exe --integration path-to-older-pack.zip --online after publishing to validate the live feed and roll back both install modes. Live loader, power dispatch, map playability and balance still need testing.


