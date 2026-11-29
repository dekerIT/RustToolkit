<div align="center">

# RUSTTOOLKIT

### The Windows desk for a Rust wipe.

Timers, crafting, raid costs, recycling, monuments, cameras, genetics, code locks, and Rust+. One native app, and it still works when the sites are down.

[**Website**](https://dekerit.github.io/RustToolkit/) ·
[**Download**](https://github.com/dekerIT/RustToolkit/releases/latest) ·
[Source](https://github.com/dekerIT/RustToolkit)

<br>

[![Windows 10 and 11](https://img.shields.io/badge/WINDOWS-10%20%2F%2011-F4F4F5?style=flat-square&labelColor=151517)](#download)
[![.NET 10](https://img.shields.io/badge/.NET-10-F4F4F5?style=flat-square&labelColor=151517)](#build-from-source)
[![Latest release](https://img.shields.io/github/v/release/dekerIT/RustToolkit?style=flat-square&labelColor=151517&color=F4F4F5)](https://github.com/dekerIT/RustToolkit/releases/latest)

</div>

---

Local tools open with no account. Rust+ is there when you want alarms, the map, and paired devices.

| On this PC | With Rust+ |
| --- | --- |
| Crafting, recycling, and raid tables from RustHelp | Smart Alarm, full-screen alert, and siren |
| Monument routes, camera codes, genetics, and code-lock timing | Paired server map |
| Timers, favorites, and optional Rust Notes | Smart-device status and Smart Switch controls |

## The app

<p align="center">
  <img src="assets/screenshots/timers.png" width="49%" alt="Countdown timers with a large clock and a named raid timer">
  <img src="assets/screenshots/crafting.png" width="49%" alt="Crafting page for the Assault Rifle, with favorites and ingredients">
</p>
<p align="center">
  <img src="assets/screenshots/rustplus.png" width="49%" alt="Rust+ page connected to a paired server, with map and smart alarm panels">
  <img src="assets/screenshots/raid.png" width="49%" alt="Raid page showing explosive and material cost for an armored double door">
</p>
<p align="center">
  <img src="assets/screenshots/codes.png" width="49%" alt="Code lock setup with notification, on-screen, and hold modes">
  <img src="assets/screenshots/codes-run.png" width="49%" alt="A code lock run with the current code in green and an archive of tried codes">
</p>
<p align="center">
  <img src="assets/screenshots/recycling.png" width="49%" alt="Recycling page for a metal blade across red and green recyclers">
  <img src="assets/screenshots/monuments.png" width="49%" alt="Monument guide for Sewer Branch with keycards, fuses, and loot">
</p>
<p align="center">
  <img src="assets/screenshots/cameras.png" width="49%" alt="Camera codes for Dome, Airfield, and Small Oil Rig">
  <img src="assets/screenshots/genetics.png" width="49%" alt="Genetics calculator with typed genomes and a chance to breed a target">
</p>
<p align="center">
  <img src="assets/screenshots/settings.png" width="49%" alt="Settings for starting with Windows and keeping the PC awake">
</p>

## Download

Grab the installer from the [latest release](https://github.com/dekerIT/RustToolkit/releases/latest).

- **`RustToolkit-Setup-vX.Y.Z.exe`** installs for the current Windows user, adds a Start Menu shortcut, offers a desktop shortcut, and uninstalls cleanly.

## Get started

1. Install RustToolkit and open it.
2. Continue without an account, or connect Steam / Rust+.
3. For live alarms and the map, pair a server and its Smart Alarm or devices in Rust+ in-game.
4. Open **Rust+**, pick the server, and load the map or a device.

Steam sign-in on its own does not pair a server. **Disconnect** on the Rust+ page removes the saved account and pairing from this PC.

## What you can do

- **Timers.** A large hours / minutes / seconds clock. Name it, add it, and it stays across restarts. Notifications fire at 10 minutes, 3 minutes, and when it finishes.
- **Crafting.** Search the RustHelp catalog. Recipes, research cost, loot sources, favorites, and a batch breakdown of what you still need to craft.
- **Raid.** Pick a door, wall, or turret and read the current RustHelp explosive table, with sulfur and the other materials beside each method.
- **Codes.** Time a 4-digit code-lock run. Windows notification, a yellow code on a second screen, or a code that stays until you say it failed. Tried codes land in an archive.
- **Recycling.** The four RustHelp recyclers for an item: red, powered green, green, and yellow, with pictures and amounts. Quantity multiplies the yield.
- **Monuments.** Offline keycard routes. What to bring, what you leave with, and the steps, with pictures.
- **Cameras.** Fixed computer-station codes for Dome, Airfield, both oil rigs, Missile Silo, Ferry Terminal, Radtown, Outpost, Bandit Camp, and Cargo. Click to copy.
- **Genetics.** Type six letters, `G Y H W X`. See the likely offspring and the chance of a target genome. Bank the plants that produce it, on this PC, so you can breed back after a wipe.
- **Desktop.** Tray, optional start with Windows, optional keep-awake. **F8** stops an alarm.
- **Rust+.** Alarms, pairing, the server map, device state, and Smart Switch controls.

## Build from source

Windows and the **.NET 10 SDK**. From the repository root:

```powershell
dotnet run --project .\csharp\RustToolkit.Desktop\RustToolkit.Desktop.csproj
```

```powershell
dotnet build .\csharp\RustToolkit.sln
```

Development notes are in [`csharp/README.md`](./csharp/README.md).

## Data and privacy

- Crafting, recycling, and raid tables are read from [RustHelp](https://rusthelp.com/) through an embedded WebView2 browser. The catalog is cached under `%LOCALAPPDATA%\RustToolkit\rusthelp`. Live pages need the WebView2 Runtime. A saved catalog still searches when the site is down.
- Monument routes, camera codes, and the genetics calculator are stored in the app. The genome bank is a local file, `%LOCALAPPDATA%\RustToolkit\genomes.json`.
- Rust+ credentials are protected with DPAPI for the current Windows user. Timers, favorites, and settings stay under `%LOCALAPPDATA%\RustToolkit`.
- Maps and device states refresh when you ask. Rust+ depends on Steam, Facepunch, and the RustPlusApi package.

## License

Original code and assets are proprietary. [`LICENSE`](./LICENSE) covers viewing the source and using unmodified releases. Third-party licenses are in [`csharp/THIRD-PARTY-NOTICES.md`](./csharp/THIRD-PARTY-NOTICES.md).

## Roadmap

- [ ] Check Steam sign-in, disconnect, Smart Alarm, pairing, map load, and device controls on a live server.
- [ ] Tighten Rust+ reconnect and map markers.
- [ ] Optional smart-device automations and a clearer first pairing.
- [ ] Keep checking RustHelp tables against the current wipe.

---

RustToolkit is an independent fan project. It is not affiliated with Facepunch Studios. Rust and related names belong to their owners.
