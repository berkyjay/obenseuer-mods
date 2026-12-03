using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using HarmonyLib;

namespace BatchCrafting;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log;
    internal static ConfigEntry<int> BatchSize;
    internal static ConfigEntry<bool> KeepRunning;

    private void Awake()
    {
        Log = Logger;
        BatchSize = Config.Bind("Batch", "BatchSize", 5,
            "How many crafts the Craft ×N button stages; 0 for as many as the ingredients allow. " +
            "Right-clicking the button steps through 2, 3, 5, 10 and Max, and saves the choice here.");
        KeepRunning = Config.Bind("Stations", "KeepRunningWhenAway", true,
            "true: hands-on stations (the Lathe, workbenches, ...) keep crafting after you close them, like a stove. " +
            "false: they pause when you leave, as in the unmodded game.");
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll(typeof(Plugin).Assembly);
        Log.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded");
    }

    private void Update()
    {
        try
        {
            WalkAway.Tick();
        }
        catch (System.Exception exception)
        {
            Log.LogError(exception);
        }
    }
}

// The crafting panel's recipe info re-creates its Craft button every time it shows a recipe,
// which includes after every craft. Add the batch button beside it each time. Only the crafting
// panel's (manufacturing stations); planters and process stations have their own panels.
[HarmonyPatch(typeof(RecipeInfoUI), nameof(RecipeInfoUI.ShowRecipe))]
internal static class AddBatchButton
{
    private static void Postfix(RecipeInfoUI __instance, Recipe recipe)
    {
        // An exception here would stop the recipe from showing.
        try
        {
            ManufacturingPanel panel = ManufacturingPanel.instance;
            if (panel != null && panel.manufacturingPanelUI.recipeListUI.recipeInfo == __instance)
            {
                BatchButton.For(__instance).Shown(recipe);
            }
        }
        catch (System.Exception exception)
        {
            Plugin.Log.LogError(exception);
        }
    }
}
