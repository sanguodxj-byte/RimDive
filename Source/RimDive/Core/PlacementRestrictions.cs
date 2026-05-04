using Verse;
using RimWorld;
using HarmonyLib;

namespace RimDive
{
    // --- 扩展属性定�?---
    public class TerrainExtension_Submarine : DefModExtension
    {
        public bool onlyInWater = false;
    }

    public class BuildingExtension_SubmarineOnly : DefModExtension { }

    // --- 拦截放置：确保逻辑闭环 ---
    [HarmonyPatch(typeof(GenConstruct), "CanPlaceBlueprintAt")]
    public static class Patch_SubmarinePlacement
    {
        public static void Postfix(BuildableDef entDef, IntVec3 center, Map map, ref AcceptanceReport __result)
        {
            if (!__result.Accepted) return;

            // 1. 限制【潜艇甲板】只能铺设在水里
            if (entDef is TerrainDef terrain && terrain.HasModExtension<TerrainExtension_Submarine>())
            {
                TerrainDef currentTerrain = map.terrainGrid.TerrainAt(center);
                if (!currentTerrain.IsWater)
                {
                    __result = "潜艇甲板必须铺设在深海区域。";
                }
                }

                // 2. 限制【潜艇组件】只能安装在【潜艇甲板】上
                if (entDef is ThingDef thing && thing.HasModExtension<BuildingExtension_SubmarineOnly>())
                {
                TerrainDef currentTerrain = map.terrainGrid.TerrainAt(center);
                if (currentTerrain.defName != "Submarine_Plating")
                {
                    __result = "潜艇专用组件必须安装在潜艇甲板（Submarine Plating）上。";
                }
                }
        }
    }
}