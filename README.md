# Deadstick Demo Mods: Upgrade Unlocker & Cheats
## Built by Claude AI. 
### Inspired by PARTY_S1ZE's mods, Claude may have used some of his mod ideas to create this one. 

[PARTY_S1ZE's Repo](https://github.com/partysizzzeee/Deadstick---Demo-Performance-Mod-Unlocker)

Two [MelonLoader](https://github.com/LavaGang/MelonLoader) mods for the **Deadstick – Bush Pilot Simulator demo**:

| Mod | DLL | Menu key | What it does |
|---|---|---|---|
| **Deadstick Upgrade Unlocker** | `DeadstickUpgradeUnlocker.dll` | **F5** | Removes the demo's locks so it plays closer to the full career: upgrades, paints, Flight School, Free Flight, no world boundary, no demo ending |
| **Deadstick Cheats** | `DeadstickCheats.dll` | **F6** | Optional cheats: money, unlimited fuel, jet power, no damage, GPS, time/weather control, teleport, and more |

The two mods are **independent**. Install either one, or both.

> This is a fan mod for the free demo. If you enjoy it, please wishlist or buy the full game to support the developers. These mods aren't affiliated with or endorsed by the developers or publisher.

---

## Contents

- [Requirements](#requirements)
- [Installation](#installation)
- [Building from source](#building-from-source)
- [Using the mods](#using-the-mods)
  - [Upgrade Unlocker (F5)](#upgrade-unlocker-f5)
  - [Cheats (F6)](#cheats-f6)
- [Settings file](#settings-file)
- [Known limitations](#known-limitations)
- [Troubleshooting](#troubleshooting)
- [Uninstalling](#uninstalling)
- [Compatibility with other mods](#compatibility-with-other-mods)

---

## Requirements

- **Deadstick – Bush Pilot Simulator Demo** (Steam, Windows)
- **MelonLoader 0.7.x** installed into the demo
- To build from source: **.NET SDK** (any recent version, e.g. 8 or 10)

The demo is a **Mono** Unity build (Unity 6000.4.3f1), so the standard MelonLoader install works.

---

## Installation

### 1. Install MelonLoader

1. Download the MelonLoader installer from the [MelonLoader releases page](https://github.com/LavaGang/MelonLoader/releases).
2. Run it, select the demo's executable:
   ```
   C:\Program Files (x86)\Steam\steamapps\common\Deadstick - Bush Pilot Simulator Demo\Deadstick - Bush Pilot Simulator.exe
   ```
3. Click **Install**, then launch the game once and close it. This creates the `MelonLoader` and `Mods` folders.

### 2. Install the mods

Copy the DLL(s) you want into the game's `Mods` folder:

```
Deadstick - Bush Pilot Simulator Demo\
└── Mods\
    ├── DeadstickUpgradeUnlocker.dll   (unlocks)
    └── DeadstickCheats.dll            (cheats, optional)
```

Launch the game. The MelonLoader console should show:

```
[Deadstick Upgrade Unlocker] Loaded. Press F5 for the unlock menu.
[Deadstick Cheats] Loaded. Press F6 for the cheat menu.
```

---

## Building from source

Each mod is its own project. **Keep them in separate folders.** If both `.csproj` files are in one folder, `dotnet build` won't know which to build.

```
repo\
├── DeadstickUpgradeUnlocker\
│   ├── Mod.cs
│   └── DeadstickUpgradeUnlocker.csproj
└── DeadstickCheats\
    ├── Cheats.cs
    └── DeadstickCheats.csproj
```

1. Install the .NET SDK:
   ```powershell
   winget install Microsoft.DotNet.SDK.10
   ```
   Reopen PowerShell afterwards so `dotnet` is on your PATH.
2. Install MelonLoader into the demo and run the game once (see above). The build references DLLs from the game and MelonLoader folders.
3. If your game isn't in the default Steam location, edit `GameDir` in **both** `.csproj` files:
   ```xml
   <GameDir>C:\Program Files (x86)\Steam\steamapps\common\Deadstick - Bush Pilot Simulator Demo</GameDir>
   ```
4. Build each project:
   ```powershell
   cd DeadstickUpgradeUnlocker
   dotnet build
   cd ..\DeadstickCheats
   dotnet build
   ```
   Each build copies its DLL straight into the game's `Mods` folder.

The projects target **.NET Framework 4.7.2** and pull in the reference assemblies from NuGet, so you don't need the .NET Framework developer pack.

<details>
<summary>Build errors?</summary>

| Error | Fix |
|---|---|
| `'dotnet' is not recognized` | Install the .NET SDK and reopen PowerShell. |
| `running scripts is disabled on this system` | Run `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser`, or use Command Prompt instead. |
| `Could not find MelonLoader.dll` | Run the game once after installing MelonLoader. Older MelonLoader versions keep `MelonLoader.dll` and `0Harmony.dll` directly in `MelonLoader\` instead of `MelonLoader\net35\`. Adjust the paths in the `.csproj`. |
| `Could not find Assembly-CSharp.dll` | Check `GameDir`. The data folder must be `Deadstick - Bush Pilot Simulator_Data`. |
| `Non-string resources require...` (MSB3822/MSB3823) | Other files (e.g. a decompiled project) are inside the mod's folder. Keep each mod in its own clean folder. |

</details>

---

## Using the mods

Press the menu key in game to open a window. While it's open the mouse cursor is freed. Press the key again or click **Close** to go back to the game. Drag the window by its title bar. Every toggle is **saved automatically**.

Most toggles take effect the **next time the relevant screen opens** (e.g. reopen the maintenance or Flight School menu).

### Upgrade Unlocker (F5)

#### Aircraft
| Toggle | Default | What it does |
|---|---|---|
| Ignore upgrade level requirements | On | All upgrades and cosmetics are available regardless of reputation level. |
| Swap Parts button (upgrade shop) | On | Re-enables the maintenance menu's **Swap Parts** button, which the demo hard-disables. |
| Paid paints | On | Unlocks paints the demo marks "Unavailable in demo". |
| Masks / liveries | On | Unlocks every mask/livery. |
| Service & annual inspections | On | Restores the inspection buttons. As in the full game, they're only clickable when that inspection is due. |
| Allow these menus during the tutorial | **Off** | Lets you use maintenance/customisation during the tutorial. Off = the tutorial behaves like the full game. |

#### Progression
| Toggle | Default | What it does |
|---|---|---|
| All Flight School lessons, tabs and tests | On | Shows every lesson, unlocks the **Advanced Lessons** and **Situational Practice** tabs, and removes the demo stamp from licence tests. Tests still require the previous test, all lessons, and the reputation level. |
| Licence ratings | On | Removes the demo padlock. A rating unlocks once you've passed the previous rating's test. |
| Plushie pickups | On | Airport plushies can be collected again and count toward your collection. |
| Free Flight on main menu | On | Shows the hidden **Free Flight** button and fixes the demo's Free Flight bugs (see below). |

#### Demo limits
| Toggle | Default | What it does |
|---|---|---|
| Remove demo world boundary | On | No "Leaving Boundaries of the Demo" warning, blackout or teleport back. |
| No 7-mission demo ending | On | The demo normally ends after 7 completed missions. |
| Fix stuck "thank you" page at tutorial end | On | Fixes a demo bug where the end-of-tutorial message shows an un-clickable "Thank you for playing" page. |

#### Tutorial
**Finish tutorial now...** ends the tutorial immediately (after a confirmation click). This uses the game's own developer function, which **resets your plane's paint to default, puts you in the cockpit and moves the plane to the starting airfield**. Save from the pause menu afterwards. Normally you won't need this. The tutorial ends by itself after the mechanic's message naming your plane.

#### Free Flight fixes (automatic)
The demo hid Free Flight because it doesn't work properly. With the toggle on, the unlocker:
- **Selects a save profile** before loading (the demo didn't, so the world loaded with no player and a black screen). Free Flight saves only to its own `<profile>_FreeFlight` file, so your career save isn't touched.
- **Handles places with no plane spawn point** (farms, camps, mines and other sites): it spawns you on the place's runway if it has one, otherwise at its cargo drop area, otherwise at the starting airport. The console says which.
- **Marks places with no terrain** as `(no ground)` in the airport list. See [Known limitations](#known-limitations).

### Cheats (F6)

All cheats are **off by default**. They work once you're loaded into the game.

#### Money
- **+ $10,000 / + $100,000**: deposits money. Your balance is shown underneath.
- **Free upgrades, paints, repairs & fuel**: shop purchases cost $0, and you can buy even if you can't afford it. Landing fees, fines and loans are unaffected.

#### Aircraft
- **Unlimited fuel**: tanks stay full.
- **No damage**: uses the game's own no-damage switch, plus flap overspeed (flaps down above 74 kt) and cargo G-force damage, which the game's switch doesn't cover.
- **No blackout**: no G-force blackout and no high-altitude hypoxia (colour drain, blur, sluggish controls, blackout).
- **GPS**: shows your plane's position and heading on the map at all times, and enables the "centre on my position" button.
- **No wear**: parts never age and inspections never come due.
- **Jet power**: extra thrust in proportion to throttle. The **slider** sets strength (1 = gentle, ~10 = very fast, 40 = rocket). The engine must be running.
- **Repair & clean plane**: instant full repair and wash.

#### Reputation
- **Max pilot level**: jumps to the top rank.
- **Max all regions**: maxes reputation at every airfield, which also unlocks every region's bobbleheads.

#### Time
- **Set hour**: slider + **Set**.
- **Freeze the clock**: time of day stops.
- **Game speed x1 / x2 / x4 / x8**: speeds up the flight and clock together. Physics gets less stable at high speeds, so it's best for cruising.

#### Weather
- **Clear / Cloudy / Overcast / Rain / Storm / Fog**, plus **wind speed and direction**.
- **Normal weather**: hands control back to the game.
- Disabled during the tutorial, which scripts its own weather.

#### Teleport
Lists every airfield that has a spawn point **and** real ground in the demo, grouped by region.
- **Runway**: on the ground at the airfield's spawn point.
- **Approach**: in the air, lined up to land on its longest runway.

---

## Settings file

Settings are stored in:

```
Deadstick - Bush Pilot Simulator Demo\UserData\MelonPreferences.cfg
```

under `[DeadstickUnlocks]` (unlocker) and `[DeadstickCheats]` (cheats). To change a menu key, edit `MenuKey`, e.g.:

```toml
[DeadstickCheats]
MenuKey = "F7"
```

Valid names are Unity `KeyCode` names (`F1`–`F12`, `Insert`, `Home`, `Keypad5`, ...). Avoid **F8–F11** if you also use the performance or other demo mods, which use those keys.

---

## Known limitations

### Part of the map isn't in the demo
The island's terrain is built from a grid of 8 × 8 tiles. **The demo ships only 36 of the 64 tiles** (a 6 × 6 block). The east and north edges are missing. The airports and buildings out there *are* in the demo, but the **ground under them isn't**, so you'll see floating rocks and stretched scenery, and fall through the world.

| Region | Status |
|---|---|
| 1 (demo area) | Complete |
| 2 | Almost complete (Meyer has no ground) |
| 3 | Complete |
| 4 | Complete (incl. Oakden) |
| 5 | **Mostly missing**: only Halsall has ground (Sparks, Darnbrough, Patel, Yarwood don't) |
| 6 | **Mostly missing**: only Yates and about half the sites have ground (Quick, Scott, Bennett don't) |

This is missing content and can't be fixed by a mod. The Free Flight list marks these places `(no ground)`, and Teleport hides them.

### Other notes
- **Sites aren't airports.** About 120 locations (farms, mines, camps, cabins, fisheries) are bush landing sites with delivery areas and no runway. That's by design, not a demo cut.
- **Loading the world twice in one session can crash** the demo (e.g. Free Flight → main menu → Free Flight). Restart the game between trips if it happens.
- **Story missions beyond the demo area** may be incomplete; it's impossible to tell from the files.
- **The weather override's on/off state is saved** with your game. Press **Normal weather** before saving if you want the game's own weather next time.
- **Cheats that change progress** (money, free purchases, max reputation) are saved permanently. Use a separate save if you want to keep your career clean.
- **Demo saves** will probably not carry over to the full game.
- **No new planes or floats.** The demo has one aircraft (the Steed STOL), and there's no seaplane or float code in the files.

---

## Troubleshooting

**Where are the logs?**
- MelonLoader console / `MelonLoader\Latest.log`: mod messages (look for `[Deadstick ...]` lines). Previous sessions are in `MelonLoader\Logs\`.
- Unity log: `%USERPROFILE%\AppData\LocalLow\Mythwright\Deadstick - Bush Pilot Simulator\Player.log` (`Player-prev.log` is the previous launch).

| Problem | Try |
|---|---|
| Menu doesn't open | Check the console shows `Loaded. Press F5/F6`. Check `MenuKey` in the settings file. |
| A button is still greyed out | You may still be in the tutorial, which locks many menus. Finish it (or use **Finish tutorial now**). |
| Black screen loading Free Flight | Make sure the unlocker is up to date and **Free Flight on main menu** is on. If it persists, check `Player.log` for the first error. |
| Fell through the world | You're somewhere with no terrain in the demo. See [Known limitations](#known-limitations). |
| Stuck on a "Thank you for playing" page | Alt+F4, make sure **Fix stuck "thank you" page** is on, reload your save. |

---

## Uninstalling

Delete `DeadstickUpgradeUnlocker.dll` and/or `DeadstickCheats.dll` from the `Mods` folder. To remove MelonLoader entirely, run its installer and choose **Uninstall**, or verify the game files in Steam.

Things the mods changed **inside your save** (purchases, reputation, money, unlocked plushies, the weather override flag) stay after uninstalling.

---

## Compatibility with other mods

- **Deadstick Perf (DeadstickPerf.dll)**: compatible. It uses F9–F11.
- **Deadstick Unlocker (DeadstickUnlocker.dll, F8)**: overlaps with this unlocker (world boundary, mission cap, Flight School). It works alongside, but **turn off its duplicate options** so the two don't fight.

---

## How it works

Both mods use [Harmony](https://github.com/pardeike/Harmony) patches (bundled with MelonLoader) on the game's `Assembly-CSharp.dll`. Where possible they call the game's own functions (purchases, respotting, reputation, repairs, weather) rather than re-implementing them, and every patch is gated by its menu toggle, so switching a toggle off restores the game's normal behaviour.
