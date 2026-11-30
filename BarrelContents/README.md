# Barrel Contents

A BepInEx mod for Obenseuer that shows what's in a barrel when you look at it.

The game shows how full a barrel is but not what's in it, as in
"Blue Plastic Barrel (46%)". With this mod the same line reads
"Blue Plastic Barrel (Diesel, 116.2/250 L)".

- It works on every liquid tank the game shows a percentage for: barrels, IBC
  containers, and sinks that draw from a tank.
- Empty tanks, locked tanks and mains taps look the same as before.
- Mashing and Fermenting Barrels are crafting stations, so they don't change.

## Install

You need BepInEx 6 in the game folder first; see
[Installing BepInEx](../README.md#installing-bepinex).

1. Download `BarrelContents-<version>.zip` from this mod's
   [release](https://github.com/berkyjay/obenseuer-mods/releases?q=barrel-contents).
2. Unzip it into the game folder, so the DLL ends up in
   `BepInEx\plugins\BarrelContents\`.

To remove it, delete `BepInEx\plugins\BarrelContents\`.

It has no settings.
