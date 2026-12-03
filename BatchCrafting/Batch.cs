using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using OS.Items;
using UnityEngine;

namespace BatchCrafting;

// A batch is one ordinary craft in one crafting slot that stands for N crafts of its recipe. It
// takes N crafts' ingredients when it starts and runs N times as long. When it finishes, the
// game's CreateItems runs N times, so each craft rolls its own failure, quality and skill gain,
// exactly as N separate crafts would.
//
// The game saves a craft in progress with its CraftingInputData, so the batch is kept there and
// survives saving, loading and leaving the map:
// - processTimeFactor, which the game multiplies the craft time by, is multiplied by N;
// - fullyGrownAge holds -N. The game only sets that field when an ingredient is an animal and only
//   reads it at planters, so a negative value never comes from the game.
// Without this mod, a batch in progress would finish as a single craft.
internal static class Batch
{
    private static readonly AccessTools.FieldRef<CraftingBase, Recipe> SelectedRecipe =
        AccessTools.FieldRefAccess<CraftingBase, Recipe>("selectedRecipe");

    private static readonly MethodInfo CompareRecipeToItems =
        AccessTools.Method(typeof(CraftingBase), "CompareRecipeToItems");

    private static readonly MethodInfo CreateItems = AccessTools.Method(typeof(CraftingBase), "CreateItems");

    internal static readonly AccessTools.FieldRef<manufacturing, List<CraftInProgress>> Crafts =
        AccessTools.FieldRefAccess<manufacturing, List<CraftInProgress>>("craftsInProgresses");

    // Set only while Start calls the game's Craft, for the RemoveItems patch.
    internal static manufacturing Starting;
    internal static int StartingCount;

    // Set while a finished batch calls CreateItems once per craft.
    internal static bool Expanding;

    // Recipes that take time, put their output in slots, and don't use containers. The two
    // petri dish recipes belong to the Petri Dish Batch mod.
    internal static bool Eligible(manufacturing station, Recipe recipe)
    {
        if (station == null || recipe == null || station.Autocraft || recipe.ProcessTime <= 0
            || recipe.variantItemCategory != VariantCategory.None || recipe.ID == 10929 || recipe.ID == 10930)
        {
            return false;
        }
        if (recipe.Output == null || recipe.OutputFail == null)
        {
            recipe.SetItems();
        }
        return Outputs(recipe).All(item => item != null && (item.Categories == null || !item.Categories.Contains("Liquid")));
    }

    private static IEnumerable<Item> Outputs(Recipe recipe) =>
        (recipe.Output?.Keys ?? Enumerable.Empty<Item>()).Concat(recipe.OutputFail?.Keys ?? Enumerable.Empty<Item>());

    // How many crafts the station's ingredients allow, 0 if not even one. The game's own count
    // (GetRecipeMultiplier) is only a starting point: it's checked against the game's ingredient
    // test for that many crafts, since Craft itself never checks and a batch takes N crafts'
    // worth of whatever is there.
    internal static int MaxCrafts(manufacturing station)
    {
        Recipe recipe = SelectedRecipe(station);
        if (recipe == null || !(bool)CompareRecipeToItems.Invoke(station, new object[] { recipe, null, false, true }))
        {
            return 0;
        }
        int count = Mathf.Clamp(station.GetRecipeMultiplier(recipe), 1, 999);
        while (count > 1 && !HasIngredientsFor(station, recipe, count))
        {
            count--;
        }
        return count;
    }

    private static bool HasIngredientsFor(manufacturing station, Recipe recipe, int count)
    {
        if (recipe.Input == null)
        {
            recipe.SetItems();
        }
        Recipe scaled = recipe.ShallowCopy();
        scaled.Input = recipe.Input.ToDictionary(input => input.Key, input => input.Value * count);
        return CraftingBaseHelperFunctions.StorageHasRequiredItems(scaled, station.InputSlots, out _);
    }

    // Starts a batch of count crafts of the station's selected recipe. Returns a message saying why
    // it didn't, or null.
    internal static string Start(manufacturing station, int count)
    {
        Recipe recipe = SelectedRecipe(station);
        if (!Eligible(station, recipe))
        {
            return "This recipe can't be batched";
        }
        if (count < 2 || MaxCrafts(station) < count)
        {
            return $"Not enough ingredients for {count} crafts";
        }
        if (!OutputsFit(station, recipe, count))
        {
            return $"Not enough room in the {station.ManuName} for the output of {count} crafts. Pick a smaller number or empty it";
        }
        List<CraftInProgress> crafts = Crafts(station);
        int before = crafts.Count;
        Starting = station;
        StartingCount = count;
        try
        {
            station.Craft();
        }
        finally
        {
            Starting = null;
        }
        if (crafts.Count <= before)
        {
            return "The station didn't start (no power, or every slot busy)";
        }
        CraftInProgress craft = crafts[crafts.Count - 1];
        Ui.Tell("Batch crafting", $"{station.ManuName}: {count} × {recipe.Name} started, {Ui.Duration(craft.timer?.timeInSeconds ?? 0)}");
        return null;
    }

    // Whether the output of count crafts fits in the station, counting for each item the larger of
    // what success and failure give. Only the station counts: the batch may finish while the player
    // is away, and the game then drops what doesn't fit on the floor.
    private static bool OutputsFit(manufacturing station, Recipe recipe, int count)
    {
        Storage storage = station.OutputStorage ?? station.InputOutputStorage;
        if (storage == null || storage.Slots == null)
        {
            return false;
        }
        Dictionary<Item, float> worst = new Dictionary<Item, float>();
        foreach (KeyValuePair<Item, float> output in (recipe.Output ?? new Dictionary<Item, float>()).Concat(recipe.OutputFail ?? new Dictionary<Item, float>()))
        {
            if (output.Key != null)
            {
                worst[output.Key] = Mathf.Max(worst.TryGetValue(output.Key, out float seen) ? seen : 0f, output.Value);
            }
        }
        HashSet<SlotController> claimed = new HashSet<SlotController>();
        foreach (KeyValuePair<Item, float> output in worst)
        {
            Item item = output.Key;
            int remaining = Mathf.Max(1, Mathf.CeilToInt(output.Value)) * count;
            object[] meta = item.CloneMeta();
            foreach (SlotController slot in storage.Slots)
            {
                if (slot == null || claimed.Contains(slot))
                {
                    continue;
                }
                bool wasEmpty = slot.itemStack.IsEmpty();
                SlotController.SlotHasSpaceForItem(item, slot, slot.itemStack, out int left, -1, remaining, 0, meta);
                if (left < remaining)
                {
                    if (wasEmpty)
                    {
                        claimed.Add(slot);
                    }
                    remaining = left;
                }
                if (remaining <= 0)
                {
                    break;
                }
            }
            if (remaining > 0)
            {
                return false;
            }
        }
        return true;
    }

    internal static int CountOf(CraftingBase.CraftingInputData inputData) =>
        inputData != null && inputData.fullyGrownAge <= -2 ? -inputData.fullyGrownAge : 1;

    // Runs the game's CreateItems once per craft of a finished batch.
    internal static bool Finish(CraftingBase station, Recipe recipe, List<KeyValuePair<ItemStack, int>> usedItemReferences,
        bool forcefail, CraftingBase.CraftingInputData inputData, int hasBeenDoneInSeconds)
    {
        int count = CountOf(inputData);
        inputData.fullyGrownAge = 0;
        int succeeded = 0;
        Expanding = true;
        try
        {
            for (int i = 0; i < count; i++)
            {
                // Only the first call gets the containers to hand back; batches never have any.
                List<KeyValuePair<ItemStack, int>> references = i == 0 ? usedItemReferences : new List<KeyValuePair<ItemStack, int>>();
                if ((bool)CreateItems.Invoke(station, new object[] { recipe, references, 1, forcefail, inputData, hasBeenDoneInSeconds }))
                {
                    succeeded++;
                }
            }
        }
        finally
        {
            Expanding = false;
        }
        string failed = succeeded < count ? $", {count - succeeded} failed" : "";
        Ui.Tell("Batch crafting", $"{station.ManuName}: {count} × {recipe.Name} done{failed}");
        return succeeded > 0;
    }
}

// Starting a batch: take N crafts' ingredients, and mark the craft.
[HarmonyPatch(typeof(CraftingBase), "RemoveItems")]
internal static class TakeBatchIngredients
{
    private static void Prefix(CraftingBase __instance, ref int multiples, bool dontRemoveItems, ItemStack[] items, out bool __state)
    {
        // dontRemoveItems is the recipe panel working out what to show.
        __state = Batch.Starting != null && __instance == Batch.Starting && !dontRemoveItems && items == null && multiples == 1;
        if (__state)
        {
            multiples = Batch.StartingCount;
        }
    }

    private static void Postfix(CraftingBase.CraftingInputData inputData, bool __state)
    {
        if (__state && inputData != null)
        {
            inputData.processTimeFactor *= Batch.StartingCount;
            inputData.fullyGrownAge = -Batch.StartingCount;
        }
    }
}

// Finishing a batch: one CreateItems per craft.
[HarmonyPatch(typeof(CraftingBase), "CreateItems")]
internal static class FinishBatch
{
    private static bool Prefix(CraftingBase __instance, Recipe recipe, List<KeyValuePair<ItemStack, int>> usedItemReferences, int multiples,
        bool forcefail, CraftingBase.CraftingInputData inputData, int hasBeenDoneInSeconds, ref bool __result)
    {
        if (Batch.Expanding || multiples != 1 || !(__instance is manufacturing) || Batch.CountOf(inputData) < 2)
        {
            return true;
        }
        try
        {
            __result = Batch.Finish(__instance, recipe, usedItemReferences, forcefail, inputData, hasBeenDoneInSeconds);
        }
        catch (System.Exception exception)
        {
            Plugin.Log.LogError(exception);
        }
        return false;
    }
}
