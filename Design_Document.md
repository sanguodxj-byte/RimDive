# Barotrauma Rim - 模组架构设计方案

## 1. 核心概述
本模组旨在将《潜渊症》(Barotrauma) 的深海生存与战斗体验引入 RimWorld。
核心依赖：RimWorld 1.6 Odyssey DLC。

## 2. 核心机制设计

### A. 深海地图 (Abyssal Environment)
*   **机制重用**：利用 Odyssey 的“真空(Vacuum)”系统模拟深海“水压与缺氧”。
*   **实现方式**：
    *   在 `BiomeDef` 中添加 `inVacuum` 属性，使室外地图默认具有真空惩罚。
    *   通过 Harmony Patch，将 UI 上的 "Vacuum" 提示在深海 Biome 下替换为 "High Water Pressure"。
    *   玩家必须建造“气密性(Airtight)”墙壁（如 `SubmarineHull`）来维持内部压力。

### B. 潜艇系统 (Submarine System)
*   **移动机制**：重用 Odyssey 的 `Gravship` (逆重飞船) 逻辑。
*   **组件**：
    *   `SubmarineEngine`：潜艇核心，允许结构在大地图移动。
    *   `SubmarineHull`：高强度气密外壳，抗压等级高。
    *   `OxygenPump`：维持舱内氧气供应（重用 Odyssey 建筑）。

### C. 声呐系统 (Sonar System)
*   **功能**：定期扫描大地图，揭示隐藏的 `WorldObject`（如沉船、怪物巢穴）。
*   **实现**：`CompSubmarineSonar` 挂载在潜艇上，基于 `scanRadius` 属性进行距离检查并更新可见性。

### D. 战斗与遭遇
*   **大地图事件**：潜艇移动时会遭遇“利维坦(Leviathan)”袭击。
*   **地图生成**：生成一个四周被深海环绕的小地图，潜艇位于中心，怪物从边缘进攻。

## 3. 文件夹结构
*   `/About`: 模组元数据及 Odyssey 依赖声明。
*   `/Defs`: 包含深海 Biome、潜艇外壳、引擎、声呐的 XML 定义。
*   `/Source`: C# 逻辑，包含 Harmony 补丁和声呐逻辑。
*   `/Assemblies`: 编译后的 DLL 文件。

## 4. 后续扩展计划
1.  **水下炮塔**：允许操作员从内部控制外部安装的炮塔。
2.  **潜艇维修**：添加深海环境下的维修难度加成。
3.  **水下电力系统**：电缆必须具备防水性能。