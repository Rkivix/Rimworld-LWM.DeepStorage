using System;
using HarmonyLib;
using RimWorld;
using Verse;
namespace LWM.DeepStorage
{
    [HarmonyPatch(typeof(Thing), nameof(Thing.SplitOff))]
    public static class Patch_Thing_SplitOff
    {
        // Vanilla throws on count <= 0; return the original stack untouched instead.
        static bool Prefix(Thing __instance, ref Thing __result, int count)
        {
            if (count <= 0)
            {
                Log.WarningOnce($"[DeepStorage] SplitOff(count={count}) on {__instance}; returning original stack.",
                    __instance.def.shortHash ^ 0x5D5701F);
                __result = __instance;
                return false;
            }
            if (__instance.Spawned && __instance.def.category == ThingCategory.Item)
                __instance.Map?.GetComponent<MapComponentDS>()?.DirtyCache(__instance.Position);
            return true;
        }
    }
}
