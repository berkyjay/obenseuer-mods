# Multi-Liquid Recipes

A BepInEx mod for Obenseuer that fixes recipes that make more than one liquid.

Some Chemical Lab recipes make two or three liquids, each in its own container.
Pure Mushroom extract, for example, makes the extract and Glowing Bottoms. The
first craft works, but afterwards the recipe turns red, even though your
containers have plenty of room. The game checks the containers against only the
last liquid in the recipe, so a container that already holds one of the other
liquids stops counting. The craft itself would happily top it up.

With this mod the check matches each liquid with a container, the same way the
craft fills them: an empty container, or one that already holds that liquid and
isn't full. Each liquid needs its own container, so keep one per liquid in the
station.

Recipes it affects, all at the Chemical Lab:

- Pure Mushroom extract and Mushroom extract
- Purify water
- Urea Extraction
- Biodiesel Batch and Diesel Batch
- Vape Liquid, Mushroom Vape Liquid and Pure Mushroom Vape Liquid
- Gutter Oil and Gutter Oil Batch

Recipes that make one liquid work as before.

## Install

You need BepInEx 6 in the game folder first; see
[Installing BepInEx](../README.md#installing-bepinex).

1. Download `MultiLiquidRecipes-<version>.zip` from this mod's
   [release](https://github.com/berkyjay/obenseuer-mods/releases?q=multi-liquid-recipes).
2. Unzip it into the game folder, so the DLL ends up in
   `BepInEx\plugins\MultiLiquidRecipes\`.

To remove it, delete `BepInEx\plugins\MultiLiquidRecipes\`.

It has no settings.
