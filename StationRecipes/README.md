# Station Recipes

A BepInEx mod for Obenseuer that makes every crafting station list all of its
recipes.

The unmodded game shows a recipe at a station only when everything it needs is
already inside, or when you've learned it or made it before. A station you've
never used can look as if it has no recipes at all.

With this mod the rest of the station's recipes are in the list too, greyed out,
after the ones the game shows:

- Click a greyed-out recipe to read its ingredients, time, skill, fail chance and
  result. Its Craft or Start button stays disabled until you can make it.
- Recipes you still have to learn are at the end and say "Not learned".
- Recipes the station isn't good enough for are listed too. Their required
  modifiers are in red.
- Recipes you can make are still at the top, as before.

It covers crafting stations and the ones you load and start (kettles, stills,
fermenting containers, the Chemical Reactor). Planters are unchanged. It changes
only the list: what you can make, and how, is the same.

## Install

You need BepInEx 6 in the game folder first; see
[Installing BepInEx](../README.md#installing-bepinex).

1. Download `StationRecipes-<version>.zip` from this mod's
   [release](https://github.com/berkyjay/obenseuer-mods/releases?q=station-recipes).
2. Unzip it into the game folder, so the DLL ends up in
   `BepInEx\plugins\StationRecipes\`.

To remove it, delete `BepInEx\plugins\StationRecipes\`.

It has no settings.
