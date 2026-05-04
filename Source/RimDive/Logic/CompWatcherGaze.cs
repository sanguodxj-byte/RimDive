using Verse;
using RimWorld;
using System.Linq;
using System.Collections.Generic;

namespace RimDive
{
    public class CompProperties_WatcherGaze : CompProperties
    {
        public float gazeRadius = 25f;
        public CompProperties_WatcherGaze() { this.compClass = typeof(CompWatcherGaze); }
    }

    public class CompWatcherGaze : ThingComp
    {
        public CompProperties_WatcherGaze Props => (CompProperties_WatcherGaze)props;

        public override void CompTick()
        {
            base.CompTick();
            
            if (!parent.Spawned || parent.Destroyed || parent.Map == null) return;

            // �?200 刻（�?3.3 秒）施加一次精神波
            if (parent.IsHashIntervalTick(200))
            {
                ApplyPsychicGaze();
            }
        }

        private void ApplyPsychicGaze()
        {
            float radius = Props.gazeRadius;
            Map map = parent.Map;

            // 获取范围内的所有生�?
            List<Pawn> pawnsInRange = map.mapPawns.AllPawnsSpawned
                .Where(p => !p.Dead && p.Position.DistanceTo(parent.Position) <= radius)
                .ToList();

            foreach (Pawn pawn in pawnsInRange)
            {
                // 如果是人�?殖民者，施加恐慌和恶心效�?
                if (pawn.RaceProps.Humanlike && pawn.Faction == Faction.OfPlayer)
                {
                    // 添加恶心 Hediff (如果原版没有，则造成轻微化学损伤或呕�?
                    if (pawn.needs?.mood != null)
                    {
                        // 强迫呕吐
                        if (Rand.Value < 0.1f)
                        {
                            pawn.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Vomit), Verse.AI.JobCondition.InterruptForced);
                        }
                    }

                    // 增加恐慌值：由于 RimWorld 没有单独的“恐惧”条，我们可以通过施加特殊的负面心情或提高精神崩溃阈值来实现�?
                    // 1.6 特性：异象 DLC 的精神控制或压抑�?
                    HealthUtility.AdjustSeverity(pawn, HediffDefOf.PsychicShock, 0.05f); 
                }
                // 如果是其他深海怪物，施加狂�?(Frenzy) Buff
                else if (pawn.Faction != Faction.OfPlayer && pawn != this.parent)
                {
                    // 施加战斗激素：增加移动速度和攻击力
                    // 在此假设存在一个自定义或原版的战斗刺激 Hediff，比�?GoJuiceHigh 效果的变�?
                    if (!pawn.health.hediffSet.HasHediff(HediffDef.Named("WatcherFrenzy")))
                    {
                        Hediff frenzy = HediffMaker.MakeHediff(HediffDef.Named("WatcherFrenzy"), pawn);
                        pawn.health.AddHediff(frenzy);
                    }
                }
            }
        }
    }
}