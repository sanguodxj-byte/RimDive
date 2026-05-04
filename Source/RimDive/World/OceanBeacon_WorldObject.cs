using RimWorld;
using RimWorld.Planet;
using Verse;
using System.Collections.Generic;

namespace RimDive
{
    public class OceanBeacon_WorldObject : WorldObject
    {
        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Caravan caravan)
        {
            foreach (var opt in base.GetFloatMenuOptions(caravan))
            {
                yield return opt;
            }

            if (caravan is SubmarineCaravan subCaravan)
            {
                yield return new FloatMenuOption("停靠并进入信标站", () =>
                {
                    DockWithBeacon(subCaravan);
                });
            }
        }

        private void DockWithBeacon(SubmarineCaravan caravan)
        {
            // Logic to generate/load the beacon station map
            // Since this is a specialized station, we could use a MapParent or simple Site logic
            // In 1.6, we can trigger a map generation for the beacon station interiors.
            Messages.Message("对接成功。正在开启平衡舱门，请在进入站内前确保压力稳定。", MessageTypeDefOf.PositiveEvent);
            
            // Generate or find existing map
            // In 1.6, WorldObject doesn't directly have a Map. We check the MapParent if it exists.
        }
    }
}