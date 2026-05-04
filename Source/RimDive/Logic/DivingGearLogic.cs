using Verse;
using RimWorld;
using HarmonyLib;
using System.Linq;
using Verse.AI;
using System.Collections.Generic;
using UnityEngine;

namespace RimDive
{
    // --- 氧气罐属性定义 ---
    public class CompProperties_OxygenTank : CompProperties
    {
        public float consumeRatePerTick = 0.05f; // 耐久消耗速度
        public CompProperties_OxygenTank() { this.compClass = typeof(CompOxygenTank); }
    }

    // --- 氧气罐逻辑 ---
    public class CompOxygenTank : ThingComp
    {
        public CompProperties_OxygenTank Props => (CompProperties_OxygenTank)props;
        
        // 当耐久度大于 1% 时生效
        public bool IsFunctioning => parent.HitPoints > (parent.MaxHitPoints * 0.01f);

        public override void CompTick()
        {
            base.CompTick();
            // 如果被装备且处于激活状态，消耗耐久
            if (parent.ParentHolder is Pawn_ApparelTracker apparelTracker)
            {
                Pawn pawn = apparelTracker.pawn;
                if (pawn.IsHashIntervalTick(60) && IsFunctioning) // 每秒检查
                {
                    // 仅在非气密区域（深海/真空）时消耗耐久
                    var mapComp = pawn.Map?.GetComponent<SubmarineMapComponent>();
                    bool needsOxygen = false;
                    
                    if (mapComp != null && mapComp.IsDeepSea)
                    {
                        District district = pawn.GetDistrict();
                        // 1.6 优化：判定是否处于暴露环境（连接地图边缘或有屋顶缺口）
                        if (district == null || district.TouchesMapEdge || (district.Room != null && district.Room.OpenRoofCount > 0))
                        {
                            needsOxygen = true;
                        }
                    }

                    if (needsOxygen)
                    {
                        // 1.6 优化：直接扣除耐久，避免 TakeDamage 触发的 UI 攻击反馈
                        int damageAmount = Mathf.RoundToInt(Props.consumeRatePerTick * 60f);
                        parent.HitPoints = Mathf.Max(0, parent.HitPoints - damageAmount);

                        if (!IsFunctioning)
                        {
                            Messages.Message(pawn.NameShortColored + " 的氧气罐已耗尽！急需充氧。", pawn, MessageTypeDefOf.NegativeEvent);
                        }
                    }
                }
            }
        }
    }

    // --- 制氧机与充气站逻辑 ---
    public class Building_OxygenGenerator : Building
    {
        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn selPawn)
        {
            foreach (var opt in base.GetFloatMenuOptions(selPawn)) yield return opt;

            if (this.GetComp<CompPowerTrader>()?.PowerOn == true)
            {
                // 检查小人是否装备了氧气罐且耐久未满
                Apparel tank = selPawn.apparel?.WornApparel.FirstOrDefault(a => a.def.defName == "Apparel_OxygenTank");
                if (tank != null && tank.HitPoints < tank.MaxHitPoints)
                {
                    yield return new FloatMenuOption("为氧气罐充气", () =>
                    {
                        Job job = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("Submarine_RefillOxygen"), this, tank);
                        selPawn.jobs.TryTakeOrderedJob(job);
                    });
                }
            }
        }
    }

    // --- 充气工作任务 (JobDriver) ---
    public class JobDriver_RefillOxygen : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return this.pawn.Reserve(this.job.targetA, this.job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.InteractionCell);
            
            Toil refillToil = ToilMaker.MakeToil("Refill");
            refillToil.tickAction = () =>
            {
                Pawn actor = refillToil.actor;
                Building generator = (Building)actor.CurJob.targetA.Thing;
                Apparel tank = actor.CurJob.targetB.Thing as Apparel;

                if (tank == null || generator == null || !generator.GetComp<CompPowerTrader>().PowerOn)
                {
                    actor.jobs.EndCurrentJob(JobCondition.Incompletable);
                    return;
                }

                tank.HitPoints += 5; // 每刻恢复 5 点耐久
                if (tank.HitPoints >= tank.MaxHitPoints)
                {
                    tank.HitPoints = tank.MaxHitPoints;
                    actor.jobs.EndCurrentJob(JobCondition.Succeeded);
                }
            };
            refillToil.defaultCompleteMode = ToilCompleteMode.Never;
            refillToil.WithProgressBar(TargetIndex.A, () =>
            {
                Apparel tank = (Apparel)this.pawn.CurJob.targetB.Thing;
                return (float)tank.HitPoints / tank.MaxHitPoints;
            });
            yield return refillToil;
        }
    }

    // --- 免疫真空与窒息补丁 ---
    [HarmonyPatch(typeof(Pawn_HealthTracker), "AddHediff", new System.Type[] { typeof(Hediff), typeof(BodyPartRecord), typeof(DamageInfo?), typeof(DamageWorker.DamageResult) })]
    public static class Patch_PawnHealthTracker_AddHediff
    {
        public static bool Prefix(Pawn ___pawn, Hediff hediff)
        {
            if (hediff.def.defName == "VacuumExposure" || hediff.def.defName == "Asphyxiation" || hediff.def.defName == "PressureCrush")
            {
                bool hasFunctioningTank = false;

                if (___pawn.apparel != null)
                {
                    var worn = ___pawn.apparel.WornApparel;
                    for (int i = 0; i < worn.Count; i++)
                    {
                        if (worn[i].def.defName == "Apparel_OxygenTank")
                        {
                            var tankComp = worn[i].GetComp<CompOxygenTank>();
                            if (tankComp != null && tankComp.IsFunctioning)
                            {
                                hasFunctioningTank = true;
                                break;
                            }
                        }
                    }
                }

                // 氧气罐提供真空和窒息免疫（奥德赛 DLC 和原版缺氧）
                if ((hediff.def.defName == "VacuumExposure" || hediff.def.defName == "Asphyxiation") && hasFunctioningTank) 
                {
                    return false; // 拦截 Hediff 添加
                }
            }
            return true;
        }
    }

    // --- 启动时修改深水地形允许通行 ---
    [StaticConstructorOnStartup]
    public static class DeepWaterWalkablePatch
    {
        static DeepWaterWalkablePatch()
        {
            // 将原版深水修改为可通行，但具有极高的基础路径成本 (10000)
            TerrainDef deepWater = DefDatabase<TerrainDef>.GetNamedSilentFail("WaterDeep");
            if (deepWater != null)
            {
                deepWater.passability = Traversability.Standable;
                deepWater.pathCost = 10000;
            }
            TerrainDef oceanDeep = DefDatabase<TerrainDef>.GetNamedSilentFail("WaterOceanDeep");
            if (oceanDeep != null)
            {
                oceanDeep.passability = Traversability.Standable;
                oceanDeep.pathCost = 10000;
            }
        }
    }

    // --- 潜水服动态减免深水地形移动惩罚补丁 ---
    [HarmonyPatch(typeof(Verse.AI.Pawn_PathFollower), "CostToMoveIntoCell", new System.Type[] { typeof(Pawn), typeof(IntVec3) })]
    public static class Patch_CostToMoveIntoCell
    {
        public static void Postfix(Pawn pawn, IntVec3 c, ref float __result)
        {
            if (pawn.Map == null || __result < 1000f) return;
            
            TerrainDef terrain = pawn.Map.terrainGrid.TerrainAt(c);
            if (terrain.defName == "WaterDeep" || terrain.defName == "WaterOceanDeep")
            {
                // 检查是否穿着潜水服
                if (pawn.apparel != null)
                {
                    var worn = pawn.apparel.WornApparel;
                    bool hasSuit = false;
                    for (int i = 0; i < worn.Count; i++)
                    {
                        if (worn[i].def.HasModExtension<ApparelExtension_Pressure>())
                        {
                            hasSuit = true;
                            break;
                        }
                    }

                    if (hasSuit)
                    {
                        // 优化逻辑：使用倍率乘法而不是硬编码 100f
                        // 这能保留小人本身的移动能力差异
                        __result *= 0.05f; 
                        if (__result < 100f) __result = 100f; // 保证最低成本不低于平原
                    }
                }
            }
        }
    }
}