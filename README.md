# Twilight Hammer Launcher

Twilight Hammer Launcher is a Windows app for launching, updating, and customizing OctoWoW.

[Download for Windows](https://github.com/obs1deus/twilighthammer/releases/latest/download/TwilightHammerLauncher.exe) · [Release notes](https://github.com/obs1deus/twilighthammer/releases) · [OctoWoW](https://octowow.st/) · [Twilight Hammer portal](https://twilighthammer.hccpride.workers.dev/)

## Getting started

1. Run the downloaded launcher.
2. Select your writable OctoWoW folder containing WoW.exe or WoW_Modernized.exe.
3. Open **Play** to check for updates or start the game.

The full interface uses Microsoft Edge WebView2 Evergreen. The launcher offers Microsoft’s installer when the runtime is missing and can fall back to a native Windows interface.

## Play

<!-- Add Play screenshot here. -->

- **Play Now** starts your selected client. **Verify Files** checks your game installation against the published checksums.
- Opening Play checks for game updates. The page shows the current revision, update progress, and file details.
- **Latest Patch Highlights** shows three recent patch dates. Select a date to read its highlights in the launcher, then open that release’s full notes or browse the patch notes forum.

## Downloads

<!-- Add Downloads screenshot here. -->

- The sidebar shows active downloads on other screens. Click it to open the temporary **Downloads** screen.
- Game updates can download alongside addon or mod transfers. Each listed transfer shows progress and a speed estimate when available, with pause, resume, and cancel controls during download.
- Return to a regular screen from the sidebar. Game update progress is also visible on Play.

## Addons

<!-- Add Addons screenshots here. -->

- **Recommended Addons** groups curated addons by category, with search and install, update, source, and removal actions where available.
- **Installed Addons** shows installed versions and available updates. Search the list, choose **Scroll** or **Pages**, update individually or in bulk, and ignore individual update offers.
- **Discover** lets you browse and install from the OctoWoW addon catalog.
- **Add Addon** accepts public Git repository URLs from GitHub, Gitea, or Forgejo. Drop a ZIP into the dialog or browse for one. The launcher previews the addons it found before installing.
- Addon-only changes generally take effect after reloading the game UI. Restart the game if a newly installed addon does not appear.

## Client Tweaks

<!-- Add Client Tweaks screenshot here. -->

- Configure supported gameplay, camera, graphics, and audio tweaks, including AutoLogin, background sound, render distance, nameplates, and audio channels.
- Review pending changes with **Apply Tweaks** before writing them to the game. Close OctoWoW before applying changes.

## Mods

<!-- Add Mods screenshots here. -->

- **Client** manages client plugins and renderer options, including DXVK and supported DLL mods.
- **Installed** lists your MPQ patches with enable and disable switches. Import local MPQs by browsing or dropping them into the launcher.
- **Discover** features audio and visual packs with related dependencies grouped together. Supported downloads install directly into the game folder. Managed updates preserve the previous patch for restoration.
- Close OctoWoW before changing client mods or MPQs.

## History & Restore

<!-- Add History & Restore screenshot here. -->

Open **History & Restore** from Addons, Client Tweaks, or Mods to review recorded changes and restore supported backups. Backups live under <code>.twilight-toolkit/backups</code> in the game folder.

## Benilla Client (Experimental)

<!-- Add Benilla screenshot here. -->

Install or launch Benilla-Octo from its own screen. It uses your existing game data and keeps its client files, settings, and addons in a separate folder. The screen includes troubleshooting, a shortcut to its folder, and an uninstall action.

## News

<!-- Add News screenshot here. -->

Browse recent OctoWoW announcements with up to three opening paragraphs per post. **Read More** opens the full announcement, and **All Announcements** opens the forum.

## Community Tools

<!-- Add Community Tools screenshot here. -->

- **Chronicle** for raid logs, encounter timelines, damage, and healing.
- **Twilight Hammer Timers** for resets and events in your local time.
- **OctoWoW Status** for realm availability and uptime.
- **TurtleLootline** for gear planning and character builds.
- **OctoBot** for gear, talents, a 3D dressing room, realm data, and Auction House tools.

## Settings

<!-- Add Settings screenshot here. -->

- **Game Installation** changes the game folder.
- **Discord Presence** controls activity sharing. Character details are opt-in.
- **Launch Options** selects the game client. Automatic prefers the tweaked client through VanillaFixes when available.
- **Appearance** changes the theme immediately. Your choice is saved and also applies to the startup animation.
- **Logs & troubleshooting** opens the launcher log.
- **Uninstall Launcher** removes the launcher and keeps the installed game, addons, preferences, and logs.

Choose the interface language from the title bar. The launcher supports eight languages. Forum posts and highlights appear in their original language. When a newer stable launcher is available, the launcher shows an update prompt.

## Build from source

Run <code>./toolkit/Build.ps1</code> from PowerShell on Windows to build the launcher. See the [license](LICENSE), [privacy information](PRIVACY.md), and [code signing notes](CODE_SIGNING.md).
