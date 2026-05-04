using Verse;
using RimWorld;
using HarmonyLib;
using UnityEngine;
using System.Linq;

namespace RimDive
{
    // --- 模组初始化 ---
    [StaticConstructorOnStartup]
    public static class RimDiveBootstrapper
    {
        static RimDiveBootstrapper()
        {
            var harmony = new Harmony("com.rimdive.mod");
            harmony.PatchAll();
        }
    }

    // --- 地图组件：环境监�?---
    public class SubmarineMapComponent : MapComponent
    {
        public bool IsDeepSea => map.Biome.defName.Contains("Abyssal") || map.Biome.defName.Contains("DeepSea");
        private bool darknessApplied = false;

        public SubmarineMapComponent(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            base.MapComponentTick();
            
            // 应用异象 DLC 的异常黑�?(Unnatural Darkness)
            if (!darknessApplied && IsDeepSea && ModsConfig.AnomalyActive)
            {
                if (Find.TickManager.TicksGame % 250 == 0)
                {
                    GameConditionDef darknessDef = DefDatabase<GameConditionDef>.GetNamedSilentFail("UnnaturalDarkness");
                    if (darknessDef != null && !map.gameConditionManager.ConditionIsActive(darknessDef))
                    {
                        // 生成一个永久的异常黑暗条件，除非地图被销�?
                        GameCondition condition = GameConditionMaker.MakeCondition(darknessDef, 999999999);
                        condition.Permanent = true;
                        map.gameConditionManager.RegisterCondition(condition);
                        darknessApplied = true;
                    }
                }
            }
        }
    }

    // --- 深海水压伤害 ---
    [HarmonyPatch(typeof(Pawn), "Tick")]
    public static class Patch_Pawn_PressureTick
    {
        public static void Postfix(Pawn __instance)
        {
            if (!__instance.IsHashIntervalTick(60) || __instance.Map == null || __instance.Dead) return;
            
            var comp = __instance.Map.GetComponent<SubmarineMapComponent>();
            if (comp != null && comp.IsDeepSea)
            {
                // 使用 1.6 的 District (区域) 判定，比 Room 更底层且支持真空/气密性逻辑
                District district = __instance.GetDistrict();
                bool isAirtight = false;
                
                if (district != null && !district.TouchesMapEdge)
                {
                    // 在 1.6 中，District 属于 Room，气密性检查应通过所属 Room 进行
                    Room room = district.Room;
                    isAirtight = room != null && (room.OpenRoofCount == 0);
                }

                if (!isAirtight)
                {
                    // 检查装备是否有压力保护扩展
                    bool protectedBySuit = false;
                    if (__instance.apparel != null)
                    {
                        var worn = __instance.apparel.WornApparel;
                        for (int i = 0; i < worn.Count; i++)
                        {
                            if (worn[i].def.HasModExtension<ApparelExtension_Pressure>())
                            {
                                protectedBySuit = true;
                                break;
                            }
                        }
                    }

                    if (!protectedBySuit)
                    {
                        // 1.6 推荐使用更加显式的 DamageInfo 构造方式
                        DamageInfo dinfo = new DamageInfo(DamageDefOf.Crush, 8f, 0f, -1f, null, null, null, DamageInfo.SourceCategory.ThingOrUnknown);
                        __instance.TakeDamage(dinfo);
                    }
                }
            }
        }
    }

    // --- 环境滤镜逻辑 (1.6 适配中) ---
    /*
    public class MapCondition_DepthFilter : MapCondition
    {
        private FilterExtension Ext => def.GetModExtension<FilterExtension>();
        public override Color? GetColor(SkyTargetTag tag) => tag == SkyTargetTag.StandardAll ? Ext?.skyColor : null;
        public override float SkyTargetLerpFactor(Map map) => 1f;
    }
    */

    // --- 扩展属性定义集 ---
    public class ApparelExtension_Pressure : DefModExtension { public int maxSafePressureLevel = 1; }
    public class FilterExtension : DefModExtension { public Color skyColor = Color.white; public float lightIntensity = 1.0f; }
    public class WeaponExtension_StructureDamage : DefModExtension { public float wallDamageMultiplier = 1.0f; }
}