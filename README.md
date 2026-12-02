# Twilight Hammer Launcher

Twilight Hammer Launcher is a Windows app for launching, updating, and customizing OctoWoW. Manage game patches, addons, client mods, and client tweaks from one place. [OctoWoW](https://octowow.st/)

[Download the latest launcher](https://github.com/obs1deus/twilighthammertoolkit/releases/latest/download/TwilightHammerLauncher.exe) · [Release notes](https://github.com/obs1deus/twilighthammertoolkit/releases) · [Twilight Hammer guild portal](https://twilighthammer.hccpride.workers.dev/)

## Get started

1. Run the downloaded `TwilightHammerLauncher.exe` on Windows.
2. Select your writable OctoWoW folder, the one containing `WoW.exe` or `WoW_Modernized.exe`. You can change it later in **Settings → Game Installation**.
3. Open **Play** to check for a game patch or start the game. **Automatic** prefers VanillaFixes, then the Modernized client, then the standard client. Use VanillaFixes to load DLL mods.

The full interface uses Microsoft Edge WebView2 Evergreen. If the runtime is missing, the launcher offers Microsoft's signed installer. A native Windows interface is available if WebView2 cannot start.

## What you can do

| Screen | Features |
| --- | --- |
| **Play** | Check for OctoWoW patches and view linked patch notes. Game downloads can run in parallel and resume after you stop them. Use **Verify Files** for a full checksum check. |
| **Addons** | Browse recommendations, search installed addons, install from a public Git repository, and review updates. Update entries show the installed and incoming versions and can be ignored individually. |
| **Mods** | Manage client DLLs and DXVK. **Discover** features visual packs and links their dependencies. **Installed** imports `.mpq` files and switches installed patches on or off. The Reforged Buildings, Doodads, and Environment packs share one switch. |
| **Client Tweaks** | Apply supported gameplay, camera, graphics, and audio changes to the Modernized client. Review applied values and pending changes before saving. |
| **Settings** | Change the game folder, launch client, appearance, or Discord Presence. Open the launcher log to troubleshoot. |
| **Experimental** | Try Benilla-Octo in a separate client folder that uses your existing game data. |

Close OctoWoW before changing client mods, MPQ patches, client tweaks, or Sync. For addon-only changes, run `/reload` in game. If a newly installed addon is missing, restart the client.

Use **History & Restore** in Addons, Mods, or Client Tweaks to undo supported launcher changes. Backups are stored under `.twilight-toolkit\backups` in the game folder. The launcher checks for its own releases automatically and shows **Update Available** when a newer stable build is ready.

## Optional Twilight Hammer Sync

Open **Addons → Recommended Addons → Twilight Hammer Sync** to choose an edition. **Skip Sync** is the default. Sync uses a Windows scheduled task to upload eligible captures to the guild portal.

| Edition | Data sent |
| --- | --- |
| **Auction Only** | Y'Shaarj Alliance auction listings from supported scan addons. |
| **Guild Sync** | Auction data, the Twilight Hammer roster, and captured professions. Requires portal authorization. |
| **Bank and Guild Sync** | Guild Sync data plus inventory and gold captures for Twilightbank and Twilightbags. Requires guild approval. |

Manage an existing uploader in the **Twilight Hammer Sync** details. See which data each edition sends and how to stop uploads in the [privacy policy](PRIVACY.md).

## Build and test

Open PowerShell in the repository root on Windows. The first build downloads the pinned WebView2 SDK from NuGet. Some regression checks download public upstream test assets.

```powershell
.\toolkit\Build.ps1
.\toolkit\tests\Check.ps1 -Executable .\dist\Toolkit\TwilightHammerLauncher.exe
```

The launcher is written to `dist\Toolkit\TwilightHammerLauncher.exe`. The root `build.ps1` builds the standalone Sync installers.

## Project information

- [Roadmap](ROADMAP.md)
- [Addon catalog sources and credits](toolkit/CATALOG-SOURCES.md)
- [Client mods and upstream projects](toolkit/CLIENT-MODS.md)
- [Code signing policy](CODE_SIGNING.md)
- [Privacy policy](PRIVACY.md)

Launcher and Sync source are available under the [MIT License](LICENSE). Upstream addons, mods, and bundled third-party components retain their own licenses.
