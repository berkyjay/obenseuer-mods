# Obenseuer Mods

Unofficial BepInEx mods for the game Obenseuer. Free for anyone to use. These
mods are not affiliated with or supported by Loiste Interactive, so please don't
report problems with them to the developers.

Each mod works on its own: install only the ones you want. Click a mod's name for
what it does, or Download for its zip.

| Mod | Version | What it does | |
|---|---|---|---|
| [Barrel Contents](BarrelContents/README.md) | 0.1.0 | Looking at a barrel or tank shows which liquid is in it and how much | [Download](https://github.com/berkyjay/obenseuer-mods/releases/tag/barrel-contents-v0.1.0) |
| [Harvest All Button](HarvestAllButton/README.md) | 0.2.3 | One-click Harvest and Replant on every planter you own | [Download](https://github.com/berkyjay/obenseuer-mods/releases/tag/harvest-all-button-v0.2.3) |
| [Notification Log](NotificationLog/README.md) | 0.1.0 | A Log tab in the game menu that keeps past notifications | [Download](https://github.com/berkyjay/obenseuer-mods/releases/tag/notification-log-v0.1.0) |
| [Renovation Access](RenovationAccess/README.md) | 0.1.1 | Renovations no longer board up your apartments or the basement, so you can keep using them while the work goes on | [Download](https://github.com/berkyjay/obenseuer-mods/releases/tag/renovation-access-v0.1.1) |
| [Status Icon Timing](StatusIconTiming/README.md) | 0.2.0 | Need icons appear later, at 66 out of 100 instead of 33, and the Character tab shows every status icon | [Download](https://github.com/berkyjay/obenseuer-mods/releases/tag/status-icon-timing-v0.2.0) |
| [Station Recipes](StationRecipes/README.md) | 0.1.0 | Crafting stations list all of their recipes, greyed out when you can't make them | [Download](https://github.com/berkyjay/obenseuer-mods/releases/tag/station-recipes-v0.1.0) |
| [Sweep Transfer](SweepTransfer/README.md) | 0.1.0 | Hold a key and sweep the mouse over items to move them between your inventory and a container | [Download](https://github.com/berkyjay/obenseuer-mods/releases/tag/sweep-transfer-v0.1.0) |
| [Trash Bin Emptier](TrashBinEmptier/README.md) | 0.1.0 (pre-release) | Placed Trash Bins empty themselves once a day; Green Dumpsters always keep what's in them | [Download](https://github.com/berkyjay/obenseuer-mods/releases/tag/trash-bin-emptier-v0.1.0) |
| [Resource Ledger](ResourceLedger/README.md) | 0.1.0 | A web page showing where your tenement resources are and what each renovation needs, plus a recipe book. Not a BepInEx mod: it needs a small home server | [Download](https://github.com/berkyjay/obenseuer-mods/releases/tag/resource-ledger-v0.1.0) |

## Installing BepInEx

The mods need BepInEx 6, installed once:

1. Download the Unity Mono x64 build of BepInEx 6 from the
   [bleeding edge builds](https://builds.bepinex.dev/projects/bepinex_be) and
   unzip it into the game folder.
2. Run the game once so BepInEx creates its folders, then close it.

Then unzip each mod you want into the game folder. Each zip holds
`BepInEx\plugins\<ModName>\`, so it lands in the right place. To remove a mod,
delete its folder from `BepInEx\plugins\`.

## Compatibility

The mods are built for BepInEx 6 be.791 (Unity Mono). Barrel Contents, Renovation
Access, Station Recipes, Status Icon Timing and Sweep Transfer are built against game version 0.5.19,
the others against 0.5.17. Notification Log has been played on 0.5.17, and Barrel
Contents, Renovation Access, Station Recipes, Status Icon Timing and Sweep Transfer since then. Harvest All Button has been played on 0.5.16 and its code
checked against 0.5.17. Trash Bin Emptier is new and hasn't had much play yet.

A game update can break any mod. If something stops working, look in
`BepInEx\LogOutput.log` and remove the mod until it's fixed. Keep backups of your
saves.

## Building from source

You need the [.NET SDK](https://dotnet.microsoft.com/download) and a copy of the
game. From the root of this repository:

```
dotnet build HarvestAllButton\HarvestAllButton.csproj -c Release
```

The DLL is written to `HarvestAllButton\bin\Release\`.

The build expects the game in Steam's default folder,
`C:\Program Files (x86)\Steam\steamapps\common\Obenseuer`. If yours is somewhere
else, add `-p:GameDir="D:\Your\Path\Obenseuer"` to the build command.

`tools\package.ps1 <ModName>` builds a mod and makes its release zip in `dist\`.
For Resource Ledger it zips the committed files of that folder instead.
