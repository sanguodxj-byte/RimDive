using Verse;
using RimWorld;
using System.Collections.Generic;

namespace RimDive
{
    public class Building_TurretConsole : Building
    {
        public Building_TurretGun LinkedTurret;

        // 优化：使用缓存机制减少全图搜索
        public Pawn cachedOperator;
        public int lastOperatorCheckTick = -1;

        public bool IsManned => GetOperator() != null;

        public Pawn GetOperator()
        {
            if (Find.TickManager.TicksGame != lastOperatorCheckTick)
            {
                cachedOperator = this.InteractionCell.GetFirstPawn(this.Map);
                if (cachedOperator != null && (cachedOperator.Downed || cachedOperator.Dead || !cachedOperator.IsColonist))
                {
                    cachedOperator = null;
                }
                lastOperatorCheckTick = Find.TickManager.TicksGame;
            }
            return cachedOperator;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (var g in base.GetGizmos()) yield return g;
            yield return new Command_Action
            {
                defaultLabel = "链接外部炮塔",
                defaultDesc = "指定一个潜艇外部的火炮，实现跨墙体远程火控。",
                icon = ContentFinder<UnityEngine.Texture2D>.Get("UI/Icons/TurretLink"),
                action = () => Find.Targeter.BeginTargeting(new TargetingParameters { canTargetBuildings = true }, (t) => {
                    if (t.Thing is Building_TurretGun turret) LinkedTurret = turret;
                })
            };
        }

        protected override void Tick()
        {
            base.Tick();
            // 只要控制台有人操作，被链接的炮塔就视为“有人操作”(Manned)
            // 逻辑由 Patch_CompMannable_RemoteManned 驱动，此处仅负责状态维持（如果有需要）
        }
    }
}