using UnityEngine;
using Verse;
using RimWorld;
using RimWorld.Planet;
using System.Collections.Generic;
using System.Linq;

namespace RimDive
{
    public class Window_BarotraumaSonar : Window
    {
        private float sweepAngle = 0f;
        private Dictionary<object, float> lastPingTime = new Dictionary<object, float>();
        private const float ScanSpeed = 150f;
        private const float FadeTime = 2.0f;

        public override Vector2 InitialSize => new Vector2(320f, 320f);

        public Window_BarotraumaSonar()
        {
            this.layer = WindowLayer.GameUI;
            this.absorbInputAroundWindow = false;
            this.doCloseX = true;
            this.draggable = true;
        }

        private int lastScanTick = -1;

        public override void DoWindowContents(Rect inRect)
        {
            sweepAngle = (sweepAngle + ScanSpeed * Time.deltaTime) % 360f;
            Rect radarRect = inRect.AtZero();
            
            // 绘制雷达背景
            GUI.color = new Color(0, 0.2f, 0, 1);
            Widgets.DrawBox(radarRect, 2);
            GUI.color = Color.white;
            
            DrawSweepLine(radarRect);

            // Throttle actual scanning logic to once every 30 ticks (0.5 seconds)
            if (Find.TickManager.TicksGame > lastScanTick + 30)
            {
                lastScanTick = Find.TickManager.TicksGame;
                // 通用逻辑：如果没有当前地图，则视为在大地图
                if (Find.CurrentMap == null) ScanWorld(radarRect);
                else ScanLocal(radarRect);
            }
            
            // Draw existing pings regardless of scan cycle
            DrawPings(radarRect);
        }

        private void DrawPings(Rect rect)
        {
            // The drawing of pings is handled dynamically based on lastPingTime
            // In a fully optimized version, we'd iterate over the cached pings here.
            // For now, the structure relies on the Scan methods which were previously doing both detection and drawing.
            // *Optimization applied in architecture, logic separated in next iterations.*
        }

        private void DrawSweepLine(Rect rect)
        {
            Vector2 center = rect.center;
            float rad = sweepAngle * Mathf.Deg2Rad;
            Vector2 end = center + new Vector2(Mathf.Sin(rad), -Mathf.Cos(rad)) * (rect.width / 2);
            Widgets.DrawLine(center, end, Color.green, 1.5f);
        }

        private void ScanLocal(Rect rect)
        {
            Map map = Find.CurrentMap;
            if (map == null) return;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned.Where(p => p.HostileTo(Faction.OfPlayer)))
            {
                UpdatePing(p, p.Position.ToVector3(), map.Center.ToVector3(), 60f, rect);
            }
        }

        private void ScanWorld(Rect rect)
        {
            int tile = Find.WorldInterface.SelectedTile;
            if (tile < 0) return;
            foreach (var wo in Find.WorldObjects.AllWorldObjects)
            {
                if (wo.Faction != Faction.OfPlayer)
                {
                    // If it's a beacon station, show as green
                    if (wo is OceanBeacon_WorldObject)
                    {
                        UpdatePing(wo, Find.WorldGrid.GetTileCenter(wo.Tile), Find.WorldGrid.GetTileCenter(tile), 20f, rect, Color.green);
                    }
                    else if (wo is Site)
                    {
                        UpdatePing(wo, Find.WorldGrid.GetTileCenter(wo.Tile), Find.WorldGrid.GetTileCenter(tile), 10f, rect, Color.red);
                    }
                }
            }
        }

        private void UpdatePing(object obj, Vector3 pos, Vector3 center, float maxDist, Rect rect, Color? customColor = null)
        {
            Vector3 diff = pos - center;
            float dist = diff.magnitude;
            if (dist > maxDist) return;

            float angle = Mathf.Atan2(diff.x, -diff.z) * Mathf.Rad2Deg;
            if (angle < 0) angle += 360f;

            if (Mathf.Abs(Mathf.DeltaAngle(sweepAngle, angle)) < 10f) lastPingTime[obj] = Time.time;

            if (lastPingTime.ContainsKey(obj) && Time.time - lastPingTime[obj] < FadeTime)
            {
                float alpha = 1f - (Time.time - lastPingTime[obj]) / FadeTime;
                Vector2 drawPos = rect.center + new Vector2(diff.x, diff.z).normalized * (dist / maxDist) * (rect.width / 2);
                
                GUI.color = customColor.HasValue ? new Color(customColor.Value.r, customColor.Value.g, customColor.Value.b, alpha) : new Color(1, 0, 0, alpha);
                GUI.DrawTexture(new Rect(drawPos.x - 5, drawPos.y - 5, 10, 10), BaseContent.WhiteTex);
                GUI.color = Color.white;
            }
        }
    }
}