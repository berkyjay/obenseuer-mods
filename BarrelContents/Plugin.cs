using System.Globalization;
using BepInEx;
using BepInEx.Unity.Mono;
using HarmonyLib;

namespace BarrelContents;

// Barrels are LiquidStorages, whose mouse-over title is their name and how full they are
// ("Blue Plastic Barrel (46%)"). This replaces the percentage with the liquid and the litres.
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll(typeof(Plugin).Assembly);
        Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded");
    }
}

// Locked storages never get here: the game shows only their name.
[HarmonyPatch(typeof(LiquidStorage), nameof(LiquidStorage.GetTitle))]
internal static class ShowContents
{
    private static void Postfix(LiquidStorage __instance, ref string __result)
    {
        // What the game's own liquid panel shows: the storage this one draws from, if any.
        LiquidStorage external = __instance.ExternalOutputStorage;
        LiquidStorage source = external ? external : __instance;

        // Mains taps have no amount, and "(Empty)" is already right.
        if (__instance.HasInfiniteOutputCapasity() || source.IsEmpty())
        {
            return;
        }
        string liquid = source.Liquid.name;
        if (string.IsNullOrEmpty(liquid))
        {
            return;
        }
        __result = $"{__instance.title} ({liquid}, {Litres(source.LiquidAmount)}/{Litres(source.Capacity)} L)";
    }

    private static string Litres(float amount)
    {
        return amount < 0.1f ? "<0.1" : amount.ToString("0.#", CultureInfo.InvariantCulture);
    }
}
