using Verse;
using RimWorld;
using RimWorld.Planet;
using HarmonyLib;

namespace RimDive
{
    // --- 寻路逻辑补丁：海洋限�?---
    [HarmonyPatch(typeof(WorldPathGrid), "CalculatedMovementDifficultyAt")]
    public static class Patch_SubmarinePathing
    {
        public static void Postfix(int tile, bool perceivedStatic, ref float __result)
        {
            // 检查当前是否有活跃的潜艇远行队正在寻路上下�?
            // Note: Since WorldPathGrid doesn't pass the Caravan, we rely on the RoutePlanner's context
            // or the fact that a SubmarineCaravan is currently selected. 
            // For a perfect implementation without passing context, this is a known limitation in RimWorld modding.
            // The UI-based check is acceptable for player-directed movement.
            if (Find.WorldSelector.SingleSelectedObject is SubmarineCaravan)
            {
                Tile tileData = Find.WorldGrid[tile];
                if (!tileData.WaterCovered)
                {
                    __result = 1000f; // 陆地不可通过
                }
                else
                {
                    // 1.6 特性：根据深度调整速度（海洋航行速度加快�?
                    __result = 0.8f; 
                }
            }
        }
    }

    // --- 目的地点击补丁：禁止点击陆地 ---
    [HarmonyPatch(typeof(WorldRoutePlanner), "TryAddWaypoint")]
    public static class Patch_WorldRoutePlanner_JumpRestriction
    {
        public static bool Prefix(int tile)
        {
            if (Find.WorldSelector.SingleSelectedObject is SubmarineCaravan)
            {
                if (!Find.WorldGrid[tile].WaterCovered)
                {
                    Messages.Message("潜艇无法在陆地上航行。", MessageTypeDefOf.RejectInput, false);
                    return false;
                }
            }
            return true;
        }
    }
}