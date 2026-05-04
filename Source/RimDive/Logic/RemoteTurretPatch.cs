using Verse;
using RimWorld;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;

namespace RimDive
{
    // --- 跨墙操作炮塔补丁 ---
    [HarmonyPatch(typeof(CompMannable), "get_MannedNow")]
    public static class Patch_CompMannable_RemoteManned
    {
        // 性能优化：建立地图级别的控制台缓存
        private static Dictionary<Map, List<Building_TurretConsole>> consoleCache = new Dictionary<Map, List<Building_TurretConsole>>();
        private static int lastCacheUpdate = -1;

        public static void Postfix(CompMannable __instance, ref bool __result)
        {
            if (__result) return; // 如果本地已经有人操作了，直接返回

            Building parentBuilding = __instance.parent as Building;
            if (parentBuilding == null || parentBuilding.Map == null) return;

            Map map = parentBuilding.Map;

            // 优化：每 60 刻更新一次建筑列表缓存，避免每帧全图搜索
            if (Find.TickManager.TicksGame > lastCacheUpdate + 60 || !consoleCache.ContainsKey(map))
            {
                consoleCache[map] = map.listerBuildings.allBuildingsColonist
                    .OfType<Building_TurretConsole>().ToList();
                lastCacheUpdate = Find.TickManager.TicksGame;
            }

            var consoles = consoleCache[map];
            for (int i = 0; i < consoles.Count; i++)
            {
                var console = consoles[i];
                if (console.LinkedTurret == parentBuilding && console.IsManned)
                {
                    __result = true;
                    return;
                }
            }
        }
    }
}