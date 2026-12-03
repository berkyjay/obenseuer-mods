# Nexus Mods pages

Text for each mod's page on Nexus Mods, kept here so the page and the mod's
README can be updated together. Each `<ModName>.txt` holds the form fields
(name, summary, category, requirements, file) and the description in Nexus
BBCode, ready to paste.

## Putting a mod on Nexus for the first time

This has to be done on the website: the upload API can only add versions to a
file that already exists.

1. Add a mod for Obenseuer, logged in as berkyjay.
2. Fill in the fields from the mod's `.txt` file. Author: berkyjay.
3. Requirements: add BepInEx 6 as an off-site requirement (link in the file).
4. Upload the zip named in the file from `dist\` as a Main file, with the
   version given. Turn mod manager downloads off: the zips unzip straight
   into the game folder, and there's no Vortex support for this game.
5. Add at least one in-game screenshot, then publish.
6. Note the mod ID and file ID (Files tab, "Advanced") in the table below.

## Later versions

After the release on GitHub, either update the file on the website or use
the API: [Nexus-Mods/upload-action](https://github.com/Nexus-Mods/upload-action)
adds a new version to an existing file, given an API key, the file ID, the zip
and the version. Keep the page text here in step with the README.

| Mod | Nexus mod ID | Nexus file ID |
|---|---|---|
| Barrel Contents | | |
| Harvest All Button | | |
| Notification Log | | |
| Station Recipes | | |
| Status Icon Timing | | |
| Sweep Transfer | | |
