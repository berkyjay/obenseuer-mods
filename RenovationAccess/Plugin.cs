using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using HarmonyLib;
using UnityEngine;

namespace RenovationAccess;

// While a renovation runs, the game boards up the place being worked on:
// - Basement: TenementGeneralPrefabs.UpdateBasement spawns a separate "Upgrade_Basement_Blockage" object (planks,
//   pillars and signs across the basement stairs, hallway and mine entrance). It holds nothing else and isn't saved.
// - Apartments: the slot being worked on gets an "... - Under_Construction" prefab. Its root holds loose boards
//   ("Tenement_window_makeshift_001 (n)") and a sign ("sign_004b (n)") over the doors, beside the bare room or
//   balcony nested under it.
// This mod skips the basement object and hides those root-level boards and signs. The under-construction prefabs
// themselves stay, because the game tracks renovation furniture by which prefab is in place.
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log;
    internal static ConfigEntry<bool> OpenBasement;
    internal static ConfigEntry<bool> OpenApartments;

    private void Awake()
    {
        Log = Logger;
        OpenBasement = Config.Bind("General", "OpenBasement", true,
            "Don't board up the basement stairs, hallway and mine entrance during a basement renovation.");
        OpenApartments = Config.Bind("General", "OpenApartments", true,
            "Remove the boards and signs over apartment and balcony doors during apartment renovations.");
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll(typeof(Plugin).Assembly);
        Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded");
    }
}

// UpdateBasement only spawns the blockage when this returns a prefab.
[HarmonyPatch(typeof(TenementGeneralPrefabsContent), nameof(TenementGeneralPrefabsContent.GetBasementProgress))]
internal static class SkipBasementBlockage
{
    private static bool Prefix(ref GameObject __result)
    {
        if (!Plugin.OpenBasement.Value)
        {
            return true;
        }
        __result = null;
        return false;
    }
}

// Called for every apartment slot prefab after it's placed; only under-construction ones carry
// TenementUnderConstructionPrefab.
[HarmonyPatch(typeof(TenementApartmentPrefabs), "UpdateInstantiatedPrefab")]
internal static class RemoveApartmentBoards
{
    private static void Postfix(TenementApartmentPrefabs __instance, GameObject gameObject)
    {
        if (!Plugin.OpenApartments.Value || gameObject == null || gameObject.GetComponent<TenementUnderConstructionPrefab>() == null)
        {
            return;
        }
        int hidden = 0;
        foreach (Transform child in gameObject.transform)
        {
            string name = child.name;
            if (child.gameObject.activeSelf && (name.StartsWith("Tenement_window_makeshift") || name.StartsWith("sign_")))
            {
                child.gameObject.SetActive(false);
                hidden++;
            }
        }
        if (hidden > 0)
        {
            Plugin.Log.LogInfo($"Apartment {__instance.apartmentNumber}: removed {hidden} boards and signs from {gameObject.name.Replace("(Clone)", "")}");
        }
    }
}
