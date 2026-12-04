using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Unity.Mono;
using HarmonyLib;
using OS.Items;
using UnityEngine;

namespace MultiLiquidRecipes;

// Some Chemical Lab recipes make two or three liquids (Pure Mushroom extract makes the extract and
// Glowing Bottoms), and each liquid goes into its own container. Before a craft the game checks the
// containers against only the last liquid in the recipe's output list, so a container that already
// holds one of the other liquids stops counting, and the recipe can't be made again. The craft
// itself is happy to top that container up. This makes the check do what the craft does.
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll(typeof(Plugin).Assembly);
        Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded");
    }
}

// The container check is told the liquid but not the recipe, so the two callers note the recipe
// here first. Each restores what was there before, in case one call happens inside the other.
internal static class CheckedRecipe
{
    [ThreadStatic]
    internal static Recipe Current;
}

// Decides whether a recipe can be crafted with what is in the station.
[HarmonyPatch(typeof(CraftingBase), "CompareRecipeToItems")]
internal static class NoteRecipeForCraftCheck
{
    private static void Prefix(Recipe recipe, out Recipe __state)
    {
        __state = CheckedRecipe.Current;
        CheckedRecipe.Current = recipe;
    }

    private static Exception Finalizer(Exception __exception, Recipe __state)
    {
        CheckedRecipe.Current = __state;
        return __exception;
    }
}

// Shows a recipe's ingredients, with the containers row red when they're missing.
[HarmonyPatch(typeof(RecipeInfoUI), nameof(RecipeInfoUI.ShowRecipe))]
internal static class NoteRecipeForInfoPanel
{
    private static void Prefix(Recipe recipe, out Recipe __state)
    {
        __state = CheckedRecipe.Current;
        CheckedRecipe.Current = recipe;
    }

    private static Exception Finalizer(Exception __exception, Recipe __state)
    {
        CheckedRecipe.Current = __state;
        return __exception;
    }
}

[HarmonyPatch(typeof(ItemVariantManager), nameof(ItemVariantManager.StoragePanelsHasVariant))]
internal static class CheckEachLiquid
{
    private static readonly AccessTools.FieldRef<ItemVariantManager, List<ItemVariantManager.ItemVariantCategory>> Categories =
        AccessTools.FieldRefAccess<ItemVariantManager, List<ItemVariantManager.ItemVariantCategory>>("variantCategories");

    private static bool Prefix(ItemVariantManager __instance, VariantCategory category, ItemStack[] storageSlots,
        Item liquidItem, bool containersWithLiquidOnly, ref bool __result)
    {
        Recipe recipe = CheckedRecipe.Current;
        if (recipe == null || recipe.Output == null || storageSlots == null || liquidItem == null
            || category != VariantCategory.LiquidContainer || containersWithLiquidOnly)
        {
            return true;
        }
        List<KeyValuePair<Item, float>> liquids = recipe.Output
            .Where(output => output.Key != null && output.Key.Categories != null && output.Key.Categories.Contains("Liquid"))
            .ToList();
        // Recipes with one liquid were never affected, and a call about some other recipe is left alone.
        if (liquids.Count < 2 || !liquids.Any(output => output.Key.ID == liquidItem.ID))
        {
            return true;
        }
        __result = EveryLiquidHasAContainer(__instance, storageSlots, liquids);
        return false;
    }

    // Walks the liquids in the order the craft fills them, each taking containers slot by slot the
    // way ItemVariantManager.RemoveVariantLiquidContainersFromStoragePanels does: an empty container,
    // or one holding the same liquid that isn't full. A container taken for one liquid isn't there
    // for the next. The check passes when every liquid found at least one container, as the game's
    // own check never looked at whether the containers are big enough.
    private static bool EveryLiquidHasAContainer(ItemVariantManager manager, ItemStack[] slots,
        List<KeyValuePair<Item, float>> liquids)
    {
        List<ItemVariantManager.ItemVariantCategory> categories = Categories(manager);
        int[] left = new int[slots.Length];
        for (int i = 0; i < slots.Length; i++)
        {
            left[i] = ContainerUnits(categories, slots[i]);
        }
        foreach (KeyValuePair<Item, float> liquid in liquids)
        {
            float needed = liquid.Value;
            bool placed = false;
            for (int i = 0; i < slots.Length; i++)
            {
                if (left[i] <= 0)
                {
                    continue;
                }
                ItemStack slot = slots[i];
                ItemLiquidData held = Item.GetMetaOfType<ItemLiquidData>(slot.Meta);
                if (held != null && held.liquidItem != null
                    && (held.liquidItem.ID != liquid.Key.ID || held.IsMaxAmount(slot.itemAmount)))
                {
                    continue;
                }
                float size = ItemLiquidData.GetContainerSizeFromItem(slot.Meta, liquid.Key);
                if (float.IsNaN(size) || float.IsInfinity(size) || size <= 0.0001f)
                {
                    continue;
                }
                int take = needed > 0f ? Mathf.Clamp(Mathf.CeilToInt(needed / size), 1, left[i]) : 1;
                left[i] -= take;
                needed -= size * take;
                placed = true;
                if (needed <= 0f)
                {
                    break;
                }
            }
            if (!placed)
            {
                return false;
            }
        }
        return true;
    }

    // How many containers a slot holds, counted as the game counts them for this category.
    private static int ContainerUnits(List<ItemVariantManager.ItemVariantCategory> categories, ItemStack slot)
    {
        if (categories == null || slot == null || slot.itemId <= 0 || slot.itemAmount <= 0 || slot.itemReference == null)
        {
            return 0;
        }
        Item item = slot.itemReference.Item;
        if (item == null || item.Categories == null || !item.Categories.Contains("Liquid Container"))
        {
            return 0;
        }
        foreach (ItemVariantManager.ItemVariantCategory variant in categories)
        {
            if (variant.category == VariantCategory.LiquidContainer
                && variant.SlotHasVariant(VariantCategory.LiquidContainer, slot) > 0)
            {
                return slot.itemAmount;
            }
        }
        return 0;
    }
}
