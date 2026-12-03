using UnityEngine;

namespace BatchCrafting;

// The "Craft ×N" button beside a crafting station's Craft button, for recipes that take time.
// Left click starts a batch; right click steps N through 2, 3, 5, 10 and Max (what the station's
// ingredients allow). The button only shows when the game's own Craft button is enabled and the
// ingredients allow at least two crafts.
internal sealed class BatchButton : MonoBehaviour
{
    private const float Gap = 4f;

    // 0 stands for Max.
    internal static readonly int[] Sizes = { 2, 3, 5, 10, 0 };

    private RecipeInfoUI info;
    private RectTransform button;
    private Vector2 fullSize;
    private bool eligible;

    internal static BatchButton For(RecipeInfoUI info)
    {
        BatchButton batch = info.GetComponent<BatchButton>();
        if (batch == null)
        {
            batch = info.gameObject.AddComponent<BatchButton>();
            batch.info = info;
        }
        return batch;
    }

    // Called after every RecipeInfoUI.ShowRecipe on the crafting panel. ShowRecipe destroys and
    // re-creates the Craft buttons each time, which takes this button with them.
    internal void Shown(Recipe recipe)
    {
        button = null;
        manufacturing station = CraftingBase.currentCraftingBase as manufacturing;
        eligible = Batch.Eligible(station, recipe);
        if (!eligible || info.createButtonEnabled == null)
        {
            return;
        }
        fullSize = ((RectTransform)info.createButtonEnabled.transform).sizeDelta;
        button = Ui.CloneButton(info.createButtonEnabled, "Craft batch button", Press, Cycle);
        button.gameObject.SetActive(false);
        LateUpdate();
    }

    private static int Chosen(int max)
    {
        int size = Plugin.BatchSize.Value;
        return size <= 0 ? max : Mathf.Min(size, max);
    }

    private void Press()
    {
        manufacturing station = CraftingBase.currentCraftingBase as manufacturing;
        if (station == null)
        {
            return;
        }
        int count = Chosen(Batch.MaxCrafts(station));
        if (count < 2)
        {
            return;
        }
        string problem = Batch.Start(station, count);
        if (problem != null)
        {
            Ui.Tell("Batch crafting", problem);
        }
    }

    private void Cycle()
    {
        int index = System.Array.IndexOf(Sizes, Plugin.BatchSize.Value);
        Plugin.BatchSize.Value = Sizes[(index + 1) % Sizes.Length];
        LateUpdate();
    }

    // The game turns its Craft buttons on and off after ShowRecipe too (slots full, missing
    // ingredients), so the split is checked every frame.
    private void LateUpdate()
    {
        if (button == null || info == null)
        {
            return;
        }
        manufacturing station = CraftingBase.currentCraftingBase as manufacturing;
        int max = station != null && eligible && info.createButtonEnabled != null && info.createButtonEnabled.activeSelf && !info.craftingDisabled
            ? Batch.MaxCrafts(station)
            : 0;
        bool show = max >= 2;
        float half = (fullSize.x - Gap) / 2f;
        foreach (GameObject vanilla in new[] { info.createButtonEnabled, info.createButtonDisabled, info.createButtonProgress })
        {
            if (vanilla != null)
            {
                RectTransform rect = (RectTransform)vanilla.transform;
                rect.sizeDelta = show ? new Vector2(half, fullSize.y) : fullSize;
                rect.anchoredPosition = show ? new Vector2(-(half + Gap) / 2f, 0f) : Vector2.zero;
            }
        }
        button.sizeDelta = new Vector2(half, fullSize.y);
        button.anchoredPosition = new Vector2((half + Gap) / 2f, 0f);
        if (show)
        {
            Ui.SetLabel(button, Plugin.BatchSize.Value <= 0 ? $"Craft max ×{max}" : $"Craft ×{Chosen(max)}");
        }
        Ui.SetActive(button, show);
    }
}
