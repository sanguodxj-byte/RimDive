using Verse;
using RimWorld;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace RimDive
{
    // --- 接线盒逻辑 ---
    public class CompProperties_JunctionBox : CompProperties
    {
        public float deteriorationRate = 0.5f; 
        public float waterDamageRate = 15.0f;
        public CompProperties_JunctionBox() { this.compClass = typeof(CompJunctionBox); }
    }

    public class CompJunctionBox : ThingComp
    {
        public CompProperties_JunctionBox Props => (CompProperties_JunctionBox)props;

        public override void CompTick()
        {
            base.CompTick();
            
            // 降低老化频率检查以优化性能
            if (parent.IsHashIntervalTick(600)) // 10秒检查一次
            {
                // 基础自然老化 (每天衰减约 1/100 左右)
                float damage = Props.deteriorationRate * (600f / 60000f); 
                
                // 水损检查
                if (parent.Map != null)
                {
                    TerrainDef terrain = parent.Map.terrainGrid.TerrainAt(parent.Position);
                    // 如果地形是深水（由漏水引起）
                    if (terrain != null && (terrain.defName == "WaterDeep" || terrain.defName == "WaterOceanDeep"))
                    {
                        // 进水时疯狂掉血
                        damage += Props.waterDamageRate * (600f / 60f); 
                        
                        // 进水有概率短路起火
                        if (Rand.Value < 0.1f && parent.HitPoints > 0)
                        {
                            FireUtility.TryStartFireIn(parent.Position, parent.Map, 0.5f, parent);
                            Messages.Message("接线盒因进水发生短路起火。", parent, MessageTypeDefOf.NegativeEvent);
                        }
                    }
                }

                if (damage > 0)
                {
                    parent.TakeDamage(new DamageInfo(DamageDefOf.Deterioration, damage));
                }
            }
        }
    }

    // --- 排水泵逻辑 ---
    public class CompProperties_WaterPump : CompProperties
    {
        public int pumpRate = 10; // 优化：单次排水的数量
        public CompProperties_WaterPump() { this.compClass = typeof(CompWaterPump); }
    }

    public class CompWaterPump : ThingComp
    {
        public CompProperties_WaterPump Props => (CompProperties_WaterPump)props;

        public override void CompTick()
        {
            base.CompTick();
            
            // 每秒检查并抽水
            if (parent.IsHashIntervalTick(60))
            {
                CompPowerTrader power = parent.GetComp<CompPowerTrader>();
                if (power != null && power.PowerOn)
                {
                    PumpWaterInRoom();
                }
            }
        }

        private void PumpWaterInRoom()
        {
            Room room = parent.GetRoom();
            // 1.6 优化：使用更精确的区域密封性检查
            if (room == null || room.Role == RoomRoleDefOf.None) return;

            // 核心条件：只有当房间是密封的，排水泵才能起效
            if (room.TouchesMapEdge || room.OpenRoofCount > 0) return;

            Map map = parent.Map;
            // 优化：带回退的地形获取逻辑
            TerrainDef targetTerrain = DefDatabase<TerrainDef>.GetNamedSilentFail("Submarine_Plating") ?? TerrainDefOf.Concrete;

            // 优化：批处理抽水以提高效率
            int pumpedThisTurn = 0;
            var cells = room.Cells.ToList(); // 转换为列表以防集合变更
            for (int i = 0; i < cells.Count; i++)
            {
                IntVec3 c = cells[i];
                TerrainDef currentTerrain = map.terrainGrid.TerrainAt(c);
                if (currentTerrain.defName == "WaterDeep" || currentTerrain.defName == "WaterOceanDeep")
                {
                    map.terrainGrid.SetTerrain(c, targetTerrain);
                    FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted(), map, 1.0f, Color.cyan);
                    
                    pumpedThisTurn++;
                    if (pumpedThisTurn >= Props.pumpRate) break; // 达到单次抽水上限
                }
            }
        }
    }
}