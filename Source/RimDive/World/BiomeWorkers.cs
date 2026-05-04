using Verse;
using RimWorld;
using RimWorld.Planet;

namespace RimDive
{
    // --- 深渊平原生成权重 ---
    public class BiomeWorker_Abyssal : BiomeWorker
    {
        public override float GetScore(BiomeDef biome, Tile tile, PlanetTile planetTile)
        {
            if (!tile.WaterCovered) return -100f;
            if (tile.elevation < -500 && tile.elevation >= -1500) return 100f; // 深渊
            return 0f;
        }
    }

    // --- 超深渊死区生成权重 ---
    public class BiomeWorker_UltraAbyssal : BiomeWorker
    {
        public override float GetScore(BiomeDef biome, Tile tile, PlanetTile planetTile)
        {
            if (!tile.WaterCovered) return -100f;
            if (tile.elevation < -1500) return 200f; // 极深海沟
            return 0f;
        }
    }
}