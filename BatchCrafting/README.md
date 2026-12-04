# Batch Crafting

A BepInEx mod for Obenseuer that lets you queue up crafting and walk away.

## Craft ×N

Recipes that take time get a **Craft ×N** button beside Craft. It stages N
crafts of the recipe in one crafting slot: the station takes the ingredients for
all N at once and runs for N times as long. Right-click the button to change N:
2, 3, 5, 10 or Max (as many as the ingredients in the station allow). The button
shows how many it will start, and only appears when the ingredients cover at
least two.

When the batch finishes, each of the N crafts gets its own roll for failure,
quality and skill gain, exactly as if you'd made them one at a time. A
notification says how many were made and how many failed.

- Pick a number the station has room for. The output goes where the game puts
  any craft's: into the station, then into your inventory if you're at the
  station, otherwise onto the floor beside it. Items that don't stack, such as
  Yeast Strain, take one slot each.
- A batch is saved like any other craft in progress, so it carries on through
  saving, loading and leaving the map.
- Recipes that fill liquid containers don't get the button, nor do the Chemical
  Lab's petri dish recipes (see Petri Dish Batch).
- If you remove this mod while a batch is in progress, the game finishes it as a
  single craft and the rest of the ingredients are lost.

## Hands-on stations keep running

Some stations, such as the Lathe, only craft while you stand at them: closing
the panel pauses them, and the game fast-forwards time while you watch. With
this mod they keep crafting after you leave, like a stove does, and catch up on
the time you spent on other maps when you come back. While you're away time
isn't fast-forwarded, so a craft takes its full game time.

## Install

You need BepInEx 6 in the game folder first; see
[Installing BepInEx](../README.md#installing-bepinex).

1. Download `BatchCrafting-<version>.zip` from this mod's
   [release](https://github.com/berkyjay/obenseuer-mods/releases?q=batch-crafting).
2. Unzip it into the game folder, so the DLL ends up in
   `BepInEx\plugins\BatchCrafting\`.

To remove it, delete `BepInEx\plugins\BatchCrafting\`.

## Settings

In `BepInEx\config\berkyjay.obenseuer.batchcrafting.cfg`:

| Setting | Default | What it does |
|---|---|---|
| `BatchSize` | `5` | How many crafts Craft ×N stages; `0` for Max. Right-clicking the button changes it. |
| `KeepRunningWhenAway` | `true` | `false` makes hands-on stations pause when you leave, as in the unmodded game. |
