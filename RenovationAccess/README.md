# Renovation Access

A BepInEx mod for Obenseuer that stops renovations from locking you out.

While a contractor works on the tenement, the game boards up the place being
renovated, and the work can take a week of game time. With this mod you can
still go in:

- **Basement renovations** no longer put planks and signs across the basement
  stairs, the basement hallway and the mine entrance.
- **Apartment renovations** (walls, heating, water, electricity, bathroom,
  kitchen, balconies) no longer put boards and signs over the apartment's doors
  and balcony doors.

The renovation still runs as normal: same time, same price, the same
construction sounds while it's under way. The mod only removes the barriers.
For heating, water and electricity work, the game also lays a bare copy of the
apartment over the real one, which nobody sees without the mod. Once you can
walk in, the two sets of walls flicker through each other, so the mod hides the
bare copy too. When the walls themselves are being redone, the bare walls are
the only walls, so they stay. It doesn't change your save, so removing it brings the barriers
back.

When a renovation finishes, the game packs up loose items and moves furniture
out of the renovated area, as it does without the mod. Anything you leave in
that area while the work is going on may end up packed in a box or back in your
furniture inventory.

## Install

You need BepInEx 6 in the game folder first; see
[Installing BepInEx](../README.md#installing-bepinex).

1. Download `RenovationAccess-<version>.zip` from this mod's
   [release](https://github.com/berkyjay/obenseuer-mods/releases?q=renovation-access).
2. Unzip it into the game folder, so the DLL ends up in
   `BepInEx\plugins\RenovationAccess\`.

To remove it, delete `BepInEx\plugins\RenovationAccess\`.

## Settings

In `BepInEx\config\berkyjay.obenseuer.renovationaccess.cfg`, created the first
time the game runs with the mod:

| Setting | Default | What it does |
|---|---|---|
| `OpenBasement` | `true` | Leave the basement open during basement renovations |
| `OpenApartments` | `true` | Leave apartment and balcony doors open during apartment renovations |

Changes take effect the next time the tenement loads.
