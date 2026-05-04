using RimWorld;
using RimWorld.Planet;
using Verse;
using System.Linq;

namespace RimDive
{
    public class SubmarineCaravan : Caravan
    {
        // 核心属性：大地图渲染图标
        public override UnityEngine.Texture2D ExpandingIcon => ContentFinder<UnityEngine.Texture2D>.Get("UI/Icons/Submarine_Icon_Expand");

        protected override void Tick()
        {
            base.Tick();
            // 每隔一段时间消耗一次燃料（精炼燃料/木材）
            if (this.IsHashIntervalTick(2500)) // 1小时游戏时间
            {
                ConsumeFuelOnWorldMap();
            }
        }

        private void ConsumeFuelOnWorldMap()
        {
            // 从远行队物品栏中寻找燃料
            Thing fuel = this.Goods.FirstOrDefault(t => t.def == ThingDefOf.Chemfuel);
            if (fuel != null)
            {
                fuel.SplitOff(5); // 消�?个化石燃�?
            }
            else if ((fuel = this.Goods.FirstOrDefault(t => t.def == ThingDefOf.WoodLog)) != null)
            {
                fuel.SplitOff(10); // 木材低效消�?
            }
            else
            {
                Messages.Message("潜艇燃料耗尽！动力系统停摆，无法继续航行。", MessageTypeDefOf.NegativeEvent);
                // 这里可以添加逻辑：燃料耗尽导致漂流或沉没
            }
        }
    }
}