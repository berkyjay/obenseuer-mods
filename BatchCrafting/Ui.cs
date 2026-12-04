using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BatchCrafting;

internal static class Ui
{
    // A copy of one of the game's buttons, which keeps its look and sounds, next to the original.
    // The copy mustn't keep the original's Relay: that's a saved object, and a clone would write a
    // second save entry under the same GUID. Its click also went through that Relay, so the
    // button's click event is replaced too.
    internal static RectTransform CloneButton(GameObject source, string name, Action click, Action rightClick)
    {
        GameObject clone = UnityEngine.Object.Instantiate(source, source.transform.parent);
        clone.name = name;
        foreach (SavableScript saved in clone.GetComponentsInChildren<SavableScript>(true))
        {
            UnityEngine.Object.DestroyImmediate(saved);
        }
        bool wired = false;
        foreach (UnityEngine.UI.Button button in clone.GetComponentsInChildren<UnityEngine.UI.Button>(true))
        {
            button.onClick = new UnityEngine.UI.Button.ButtonClickedEvent();
            if (!wired)
            {
                button.onClick.AddListener(() => click());
                // Button only answers the left mouse button.
                button.gameObject.AddComponent<RightClick>().Pressed = rightClick;
                wired = true;
            }
        }
        if (!wired)
        {
            Plugin.Log.LogWarning($"{source.name} has no Button component; {name} won't respond to clicks");
        }
        foreach (TextMeshProUGUI label in clone.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            label.fontSizeMax = label.fontSize;
            label.fontSizeMin = 8f;
            label.enableAutoSizing = true;
        }
        return (RectTransform)clone.transform;
    }

    internal static void SetLabel(RectTransform root, string text)
    {
        if (root == null)
        {
            return;
        }
        foreach (TextMeshProUGUI label in root.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (label.text != text)
            {
                label.text = text;
            }
        }
    }

    internal static void SetActive(Component component, bool active)
    {
        if (component != null && component.gameObject.activeSelf != active)
        {
            component.gameObject.SetActive(active);
        }
    }

    internal static void Tell(string title, string message)
    {
        Plugin.Log.LogInfo($"{title}: {message}");
        Notifications.instance?.CreateNotification(title, message);
    }

    // Game time as "2h 05m" or "45m".
    internal static string Duration(int seconds)
    {
        int minutes = Mathf.Max(0, Mathf.CeilToInt(seconds / 60f));
        return minutes >= 60 ? $"{minutes / 60}h {minutes % 60:00}m" : $"{minutes}m";
    }
}

// Shares the recipe panel's Craft area between the game's Craft buttons and one extra button,
// side by side. Sizes come from the area itself, and the game's buttons are put back exactly as
// they were when the extra button isn't shown, so how the game anchors them doesn't matter.
internal sealed class SlotSplit
{
    private const float Gap = 4f;

    private struct Placement
    {
        internal RectTransform Rect;
        internal Vector2 AnchorMin;
        internal Vector2 AnchorMax;
        internal Vector2 Pivot;
        internal Vector2 SizeDelta;
        internal Vector2 Position;
    }

    private static bool logged;

    private readonly List<Placement> vanilla = new List<Placement>();
    private readonly RectTransform extra;
    private bool split;

    internal SlotSplit(RectTransform extra, params GameObject[] buttons)
    {
        this.extra = extra;
        foreach (GameObject button in buttons)
        {
            if (button != null)
            {
                RectTransform rect = (RectTransform)button.transform;
                vanilla.Add(new Placement
                {
                    Rect = rect,
                    AnchorMin = rect.anchorMin,
                    AnchorMax = rect.anchorMax,
                    Pivot = rect.pivot,
                    SizeDelta = rect.sizeDelta,
                    Position = rect.anchoredPosition
                });
            }
        }
        if (!logged && vanilla.Count > 0)
        {
            logged = true;
            Placement first = vanilla[0];
            Plugin.Log.LogInfo($"Craft button: anchors {first.AnchorMin}-{first.AnchorMax}, pivot {first.Pivot}, size {first.SizeDelta}, " +
                               $"position {first.Position}; area {((RectTransform)first.Rect.parent).rect.size}");
        }
        Place(extra, 1f);
    }

    internal void Apply(bool show)
    {
        if (show)
        {
            foreach (Placement placement in vanilla)
            {
                if (placement.Rect != null)
                {
                    Place(placement.Rect, -1f);
                }
            }
            Place(extra, 1f);
        }
        else if (split)
        {
            foreach (Placement placement in vanilla)
            {
                if (placement.Rect != null)
                {
                    placement.Rect.anchorMin = placement.AnchorMin;
                    placement.Rect.anchorMax = placement.AnchorMax;
                    placement.Rect.pivot = placement.Pivot;
                    placement.Rect.sizeDelta = placement.SizeDelta;
                    placement.Rect.anchoredPosition = placement.Position;
                }
            }
        }
        split = show;
        Ui.SetActive(extra, show);
    }

    // side -1 for the left half of the area, 1 for the right.
    private static void Place(RectTransform rect, float side)
    {
        if (rect == null || !(rect.parent is RectTransform area))
        {
            return;
        }
        Vector2 size = area.rect.size;
        float half = (size.x - Gap) / 2f;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(half, size.y);
        rect.anchoredPosition = new Vector2(side * (half + Gap) / 2f, 0f);
    }
}

internal sealed class RightClick : MonoBehaviour, IPointerClickHandler
{
    internal Action Pressed;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Pressed?.Invoke();
        }
    }
}
