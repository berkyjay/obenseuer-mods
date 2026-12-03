using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace BatchCrafting;

// Hands-on stations (manufacturing.RequirePlayer: the Lathe, workbenches and so on) pause their
// crafts when the player closes the panel or loads a save, and run (fast-forwarded) only while the
// player watches. This keeps them running when the player leaves, like a stove. Time isn't
// fast-forwarded while away; the game only does that with the panel open, which is unchanged.
//
// A craft timer saved while running catches up on the time the player spent on other maps when
// the map loads again (TimeOfDayAzure.Timer.OnLoading), as it does for stoves. The game stops
// hands-on timers again after loading, and when power comes back while the player is away, so a
// sweep restarts them every second.
internal static class WalkAway
{
    private static readonly HashSet<manufacturing> Stations = new HashSet<manufacturing>();
    private static readonly List<manufacturing> Dead = new List<manufacturing>();
    private static float nextTick;

    // The station whose own Exit is running, so its StopSpeedUpTime isn't skipped.
    internal static manufacturing Exiting;

    internal static void Register(manufacturing station)
    {
        Stations.Add(station);
    }

    internal static void Tick()
    {
        if (!Plugin.KeepRunning.Value || Time.unscaledTime < nextTick)
        {
            return;
        }
        nextTick = Time.unscaledTime + 1f;
        foreach (manufacturing station in Stations)
        {
            if (station == null)
            {
                Dead.Add(station);
                continue;
            }
            Resume(station);
        }
        foreach (manufacturing station in Dead)
        {
            Stations.Remove(station);
        }
        Dead.Clear();
    }

    // Restarts the paused crafts of a powered hands-on station the player isn't using.
    internal static void Resume(manufacturing station)
    {
        if (!Plugin.KeepRunning.Value || !station.RequirePlayer || CraftingBase.currentCraftingBase == station || !station.PoweredAndActive)
        {
            return;
        }
        List<CraftInProgress> crafts = Batch.Crafts(station);
        if (crafts == null)
        {
            return;
        }
        foreach (CraftInProgress craft in crafts)
        {
            if (craft?.timer != null && craft.timer.stopped)
            {
                craft.timer.stopped = false;
            }
        }
    }
}

[HarmonyPatch(typeof(manufacturing), "Start")]
internal static class RegisterStation
{
    private static void Postfix(manufacturing __instance)
    {
        WalkAway.Register(__instance);
    }
}

[HarmonyPatch(typeof(manufacturing), nameof(manufacturing.Exit))]
internal static class KeepCraftingOnExit
{
    private static void Prefix(manufacturing __instance)
    {
        WalkAway.Exiting = __instance;
    }

    private static void Postfix(manufacturing __instance)
    {
        WalkAway.Exiting = null;
        try
        {
            WalkAway.Resume(__instance);
        }
        catch (System.Exception exception)
        {
            Plugin.Log.LogError(exception);
        }
    }
}

// When a hands-on station's last craft finishes, the game resets the clock speed and hides the
// crafting panel's waiting clock. For a station the player has walked away from, that would cut
// short fast-forwarding at another station (or Harvest All Button's) and change another
// station's open panel. Only the station whose panel is open, or that is being closed, may do it.
[HarmonyPatch(typeof(manufacturing), nameof(manufacturing.StopSpeedUpTime))]
internal static class OnlyOpenStationResetsClock
{
    private static bool Prefix(manufacturing __instance)
    {
        return !Plugin.KeepRunning.Value || !__instance.RequirePlayer
            || CraftingBase.currentCraftingBase == __instance || WalkAway.Exiting == __instance;
    }
}
