using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using HarmonyLib;

namespace PetriDishBatch;

// The Chemical Lab's two Empty Petridish recipes (from Yeast Strain, from Bacteria Colony) take one
// dish per craft. The game's crafting code can already make several at once (its multiples
// argument, used by kettles and stills), but crafting stations always pass 1. This passes the
// number of matching dishes in the lab instead, for those two recipes only.
//
// No space check is needed: a clean dish stacks at least as high as what it came from (8, against
// 8 for Bacteria Colony and 1 for Yeast Strain), so the slots a batch empties hold all its output.
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private const int EmptyPetriDish = 17280;

    internal static ManualLogSource Log;

    private void Awake()
    {
        Log = Logger;
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll(typeof(Plugin).Assembly);
        Log.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded");
    }

    // The contents are checked as well as the IDs, in case an update changes or reuses them.
    internal static bool Applies(CraftingBase station, Recipe recipe)
    {
        if (!(station is manufacturing) || recipe == null || (recipe.ID != 10929 && recipe.ID != 10930))
        {
            return false;
        }
        if (recipe.Input == null || recipe.Output == null)
        {
            recipe.SetItems();
        }
        return recipe.Input != null && recipe.Input.Count == 1 && recipe.Input.First().Value == 1f
            && recipe.Output != null && recipe.Output.Count == 1 && recipe.Output.First().Value == 1f
            && recipe.Output.First().Key.ID == EmptyPetriDish;
    }

    internal static int DishesIn(CraftingBase station, Recipe recipe)
    {
        int input = recipe.Input.First().Key.ID;
        return station.InputSlots.Where(slot => slot != null && slot.itemId == input).Sum(slot => slot.itemAmount);
    }
}

// Starting a craft takes every matching dish. How many were really taken is kept as the length of
// the craft's currentSkins list, which the game saves with a craft in progress and otherwise only
// reads for items that have skins; an empty dish has none.
[HarmonyPatch(typeof(CraftingBase), "RemoveItems")]
internal static class TakeEveryDish
{
    private static void Prefix(CraftingBase __instance, Recipe recipe, ref int multiples, bool dontRemoveItems, ItemStack[] items, out int __state)
    {
        __state = 0;
        // dontRemoveItems is the recipe panel working out what to show.
        if (dontRemoveItems || items != null || multiples != 1 || !Plugin.Applies(__instance, recipe))
        {
            return;
        }
        int dishes = Plugin.DishesIn(__instance, recipe);
        if (dishes > 1)
        {
            __state = dishes;
            multiples = dishes;
        }
    }

    private static void Postfix(CraftingBase __instance, Recipe recipe, CraftingBase.CraftingInputData inputData, int __state)
    {
        if (__state > 0)
        {
            int taken = __state - Plugin.DishesIn(__instance, recipe);
            inputData.currentSkins = new List<int>(new int[taken]);
            Plugin.Log.LogInfo($"Emptying {taken} dishes");
        }
    }
}

[HarmonyPatch(typeof(CraftingBase), "CreateItems")]
internal static class ReturnEveryDish
{
    private static void Prefix(CraftingBase __instance, Recipe recipe, ref int multiples, CraftingBase.CraftingInputData inputData)
    {
        if (multiples == 1 && inputData?.currentSkins != null && inputData.currentSkins.Count > 1 && Plugin.Applies(__instance, recipe))
        {
            multiples = inputData.currentSkins.Count;
        }
    }
}

// Shows the batch's amounts in the recipe panel.
[HarmonyPatch(typeof(CraftingBase), nameof(CraftingBase.GetRecipeMultiplierShowValue))]
internal static class ShowBatchAmounts
{
    private static void Postfix(CraftingBase __instance, Recipe recipe, ref int __result)
    {
        if (__result == 1 && Plugin.Applies(__instance, recipe))
        {
            __result = System.Math.Max(1, Plugin.DishesIn(__instance, recipe));
        }
    }
}
