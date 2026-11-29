using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace StationRecipes;

// A station lists a recipe only once everything it needs is inside, or once the player has learned
// or made it. This adds the rest of the station's recipes to the end of the list as greyed-out
// buttons, the ones the game itself uses for learned recipes whose ingredients are missing. They
// can be opened to read what they need, and their Craft or Start button is disabled.
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log;

    private void Awake()
    {
        Log = Logger;
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll(typeof(Plugin).Assembly);
        Log.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} loaded");
    }

    // Crafting stations and the ones that are loaded and started. Planters are left alone.
    internal static bool Covers(CraftingBase station)
    {
        return station is manufacturing || station is manufacturingProcess;
    }

    // The same test RecipeListUI uses to hide a recipe that has to be learned.
    internal static bool NotLearned(Recipe recipe)
    {
        return recipe != null && recipe.RecipeRequired
            && !RecipeController.instance.HasRecipe(recipe) && !RecipeController.instance.HasLearnedRecipe(recipe);
    }
}

// The last step of RecipeListUI.UpdateRecipes before it reselects the open recipe, so an added
// recipe stays open when the list is rebuilt.
[HarmonyPatch(typeof(RecipeListUI), nameof(RecipeListUI.CreateLearnedRecipes))]
internal static class ListEveryRecipe
{
    private static readonly AccessTools.FieldRef<RecipeListUI, GameObject> DisabledPrefab =
        AccessTools.FieldRefAccess<RecipeListUI, GameObject>("recipeButtonDisabledPrefab");

    private static void Postfix(RecipeListUI __instance, List<Recipe> allRecipes, CraftingBase activeCraftingBase, float equipmentQuality, float qualityFactor)
    {
        // An exception here would stop the list from showing.
        try
        {
            if (!Plugin.Covers(activeCraftingBase) || allRecipes == null)
            {
                return;
            }
            // By name as well as ID, because the game uses some IDs twice.
            HashSet<(int, string)> listed = new HashSet<(int, string)>(__instance.currentRecipes.Select(recipe => (recipe.ID, recipe.Name)));
            GameObject disabled = DisabledPrefab(__instance);
            bool canOpen = disabled != null && disabled.GetComponent<RecipeButton>() != null;
            foreach (Recipe recipe in allRecipes.Where(recipe => recipe != null).OrderBy(Plugin.NotLearned).ThenBy(recipe => recipe.Name, StringComparer.OrdinalIgnoreCase))
            {
                if (!listed.Add((recipe.ID, recipe.Name)))
                {
                    continue;
                }
                if (recipe.Input == null)
                {
                    recipe.SetItems();
                }
                __instance.CreateButton(recipe.Name, recipe, activeCraftingBase, equipmentQuality, qualityFactor, disabled: canOpen, missingIngredients: !canOpen);
            }
        }
        catch (Exception exception)
        {
            Plugin.Log.LogError(exception);
        }
    }
}

// The game shows a recipe with everything it needs inside as makeable even when the station lacks
// its required modifiers (its Craft button is disabled). Grey that one out too. CreateButton's
// missingIngredients is the greyed-out style that the game also uses for too little skill.
[HarmonyPatch(typeof(RecipeListUI), nameof(RecipeListUI.CreateButton))]
internal static class GreyWrongStation
{
    private static void Prefix(Recipe recipe, CraftingBase activeCraftingBase, bool disabled, ref bool missingIngredients)
    {
        try
        {
            if (!disabled && Plugin.Covers(activeCraftingBase) && !RecipeInfoUI.CheckModifiers(recipe, activeCraftingBase.ModifiersWithUpgrades))
            {
                missingIngredients = true;
            }
        }
        catch (Exception exception)
        {
            Plugin.Log.LogError(exception);
        }
    }
}

// Says why a recipe stays greyed out with everything it needs inside.
[HarmonyPatch(typeof(RecipeInfoUI), nameof(RecipeInfoUI.ShowRecipe))]
internal static class SayNotLearned
{
    private const string Note = "\n<#A8211F>Not learned<color=\"white\">";

    private static readonly AccessTools.FieldRef<RecipeInfoUI, GameObject> ListPanel =
        AccessTools.FieldRefAccess<RecipeInfoUI, GameObject>("recipeInfoListPanel");

    private static void Postfix(RecipeInfoUI __instance, Recipe recipe)
    {
        try
        {
            if (!Plugin.Covers(CraftingBase.currentCraftingBase) || !Plugin.NotLearned(recipe))
            {
                return;
            }
            foreach (TextMeshProUGUI text in ListPanel(__instance).GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (text.text.Contains("\nProcess time: ") && !text.text.EndsWith(Note))
                {
                    text.text += Note;
                }
            }
        }
        catch (Exception exception)
        {
            Plugin.Log.LogError(exception);
        }
    }
}

// The disabled buttons already prevent these; this makes sure that listing a recipe never allows
// making one that hasn't been learned.
[HarmonyPatch(typeof(manufacturing), nameof(manufacturing.Craft))]
internal static class BlockUnlearnedCraft
{
    private static readonly AccessTools.FieldRef<CraftingBase, Recipe> SelectedRecipe =
        AccessTools.FieldRefAccess<CraftingBase, Recipe>("selectedRecipe");

    private static bool Prefix(manufacturing __instance)
    {
        return __instance.Autocraft || CraftingBase.currentCraftingBase != __instance || !Plugin.NotLearned(SelectedRecipe(__instance));
    }
}

[HarmonyPatch(typeof(manufacturingProcess), nameof(manufacturingProcess.StartProcess))]
internal static class BlockUnlearnedStart
{
    private static bool Prefix(manufacturingProcess __instance)
    {
        return CraftingBase.currentCraftingBase != __instance || !Plugin.NotLearned(__instance.ActiveRecipe.Key);
    }
}
