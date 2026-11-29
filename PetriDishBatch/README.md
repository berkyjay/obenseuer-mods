# Petri Dish Batch

A BepInEx mod for Obenseuer that empties petri dishes in one go.

The Chemical Lab's two **Empty Petridish** recipes (from Yeast Strain and from
Bacteria Colony) normally empty one dish per craft. With this mod, one craft
empties every matching dish in the lab, in the time one dish takes. The recipe
panel shows how many that will be.

- The two recipes stay separate: emptying Bacteria Colonies doesn't touch Yeast
  Strains.
- Emptying Yeast Strains takes every one in the lab, including those with uses
  left. Keep the ones you want out of the lab.
- No other recipe changes.
- You get a little less Chemistry experience than from emptying the dishes one by
  one.

## Install

You need BepInEx 6 in the game folder first; see
[Installing BepInEx](../README.md#installing-bepinex).

1. Download `PetriDishBatch-<version>.zip` from this mod's
   [release](https://github.com/berkyjay/obenseuer-mods/releases?q=petri-dish-batch).
2. Unzip it into the game folder, so the DLL ends up in
   `BepInEx\plugins\PetriDishBatch\`.

To remove it, delete `BepInEx\plugins\PetriDishBatch\`. A craft in progress then gives
back only one dish, so finish it first.

It has no settings.
