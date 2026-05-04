using UnityEngine;
using Verse;
using RimWorld;

namespace RimDive
{
    public class Building_SubmarineSpotlight : Building
    {
        public float curRotation = 0f;
        private static Mesh beamMesh;
        private Material beamMat;
        private SpotlightExtension Ext => def.GetModExtension<SpotlightExtension>();

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            beamMat = MaterialPool.MatFrom("Things/Special/SpotlightBeam", ShaderDatabase.TransparentPostLight, Ext.beamColor);
            beamMesh = MeshMakerPlanes.NewPlaneMesh(Ext.beamLength);
        }

        protected override void Tick()
        {
            base.Tick();
            if (!this.GetComp<CompPowerTrader>().PowerOn) return;
            curRotation = (curRotation + 1f) % 360f; // 自动旋转演示
        }

        /*
        public override void Draw()
        {
            base.Draw();
            if (!this.GetComp<CompPowerTrader>().PowerOn || beamMesh == null) return;
            Matrix4x4 matrix = Matrix4x4.TRS(DrawPos + Vector3.up * 0.1f, Quaternion.Euler(0, curRotation, 0), new Vector3(Ext.beamLength, 1, Ext.beamLength));
            Graphics.DrawMesh(beamMesh, matrix, beamMat, 0);
        }
        */
    }

    public class SpotlightExtension : DefModExtension
    {
        public float beamLength = 25f;
        public float beamWidth = 45f;
        public Color beamColor = new Color(1f, 1f, 1f, 0.5f);
    }
}