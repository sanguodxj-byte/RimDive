using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;
using System.Linq;
using System.Collections.Generic;

namespace RimDive
{
    [HarmonyPatch(typeof(GravshipUtility), "Launch")]
    public static class Patch_LaunchDistinction
    {
        public static bool Prefix(Map map)
        {
            // 检查地图上是否存在【深潜引擎】
            bool isSubmarine = map.listerBuildings.allBuildingsColonist.Any(b => b.def.defName == "Submarine_DeepDiveEngine");

            if (isSubmarine)
            {
                // 执行潜艇特有的启动程序：转换为海洋远行队
                ExecuteSubmarineLaunch(map);
                return false; // 拦截原版逆重飞船的点对点跳跃
            }

            // 如果是原版 GravEngine，允许其进行正常的奥德赛跳跃
            return true;
        }

        private static void ExecuteSubmarineLaunch(Map map)
        {
            // 1. 仪式感处理：音效与震动
            // 1.6 中 SoundDef 的播放逻辑可能有所不同，此处先确保核心流程走通
            Find.CameraDriver.shaker.DoShake(2f);

            Messages.Message("深潜仪式完成。潜艇已密封并进入深海航线。", MessageTypeDefOf.PositiveEvent);

            // 2. 收集成员与物品
            List<Pawn> pawns = map.mapPawns.AllPawns.Where(p => p.Faction == Faction.OfPlayer).ToList();
            int tile = map.Tile;

            // 3. 生成潜艇专用远行队
            // 1.6 优化：使用标准 CaravanMaker 并显式转移所有物
            SubmarineCaravan caravan = (SubmarineCaravan)CaravanMaker.MakeCaravan(pawns, Faction.OfPlayer, tile, true);
            caravan.def = DefDatabase<WorldObjectDef>.GetNamed("Submarine_CaravanObject");

            // 4. 移除旧地图与父级 (1.6 标准：Abandon)
            MapParent parent = map.Parent;
            if (parent != null)
            {
                // 确保数据清理干净，避免 Orphaned Map 错误
                Find.WorldObjects.Remove(parent);
            }
        }
    }
}