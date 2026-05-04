# Barotrauma Rim (潜渊症:边缘世界) 美术资源需求清单

本列表汇集了目前模组中通过 XML 定义的全部需要外部美术填充的资源路径。请美术团队参考此清单在 `Textures/` 文件夹下补充相应文件。

---

## 1. 世界地图对象 (World Objects & Biomes)
这些是玩家在大地图上看到的图标和地块贴图。

| 资源路径 | 尺寸建议 | 类别 | 用途说明 |
| :--- | :--- | :--- | :--- |
| `World/Biomes/AbyssalSea` | 128x128 循环 | 贴图 | 深海和超深渊生物群系的地块材质 |
| `World/WorldObjects/BeaconStation_Icon` | 64x64 | 图标 | 大地图上深海信标站的图标 (推荐使用带点绿色的机械站) |
| `World/WorldObjects/BeaconStation_Icon_Expand`| 128x128 | 图标 | 当拉远视角时，信标站放大的强调图标 |
| `World/WorldObjects/Submarine_Icon` | 64x64 | 图标 | 潜艇远行队的图标 (未直接在XML中写出，但C#中已引用) |
| `World/WorldObjects/Submarine_Icon_Expand` | 128x128 | 图标 | 潜艇远行队的放大强调图标 |

---

## 2. 潜艇建筑设施 (Submarine Buildings)
这些是需要在潜艇甲板上建造的机械与火控设施。由于 RimWorld 的正交视角，请参考原版机械设定。

| 资源路径 | 尺寸建议 | 类别 | 用途说明 |
| :--- | :--- | :--- | :--- |
| `Things/Building/SubmarineReactor` | 3x3 瓦片 | 建筑 | 潜艇核反应堆。需要有发光区域。 |
| `Things/Building/SubmarineEngine` | 5x5 瓦片 | 建筑 | 深潜压载引擎。建议表现出巨大的水泵和推进器特征。 |
| `Things/Building/Submarine/TurretConsole` | 1x1 瓦片 | 建筑 | 远程火控控制台。小人坐在前面操作武器的界面。 |
| `Things/Building/Submarine/QuestTerminal` | 1x1 瓦片 | 建筑 | 任务终端机。用于接受合同。 |
| `Things/Building/Submarine/TradeTerminal` | 1x1 瓦片 | 建筑 | 自动补给机。提供交易。 |
| `Things/Building/Submarine/JunctionBox` | 1x1 瓦片 | 建筑 | 接线盒。非常重要，建议画出杂乱的电线和警告标志。 |
| `Things/Building/Submarine/WaterPump` | 1x1 瓦片 | 建筑 | 高压排水泵。 |
| `Things/Building/Submarine/OxygenGenerator`| 2x2 瓦片 | 建筑 | 制氧机和充气站。需预留小人挂载氧气罐的槽位感。 |
| `Things/Building/SubmarineHull_Atlas` | 连结图集 | 建筑 | 潜艇外壳（抗压舱壁）。需提供 _Atlas 贴图以支持无缝连接。 |

---

## 3. 潜艇外部炮塔 (Turrets)
安装在潜艇外部的武器阵列。分为底座 (Base) 和旋转的炮塔顶端 (Top，引用原版结构)。

| 资源路径 | 尺寸建议 | 类别 | 用途说明 |
| :--- | :--- | :--- | :--- |
| `Things/Building/Submarine/Turrets/Coilgun_Base` | 2x2 瓦片 | 炮塔底座 | 外部电磁炮的基座。 |
| `Things/Building/Submarine/Turrets/DoubleCoilgun_Base` | 2x2 瓦片 | 炮塔底座 | 连装电磁炮的基座。 |
| `Things/Building/Submarine/Turrets/FlakCannon_Base` | 2x2 瓦片 | 炮塔底座 | 高射炮的基座。 |
| `Things/Building/Submarine/Turrets/Railgun_Base` | 3x3 瓦片 | 炮塔底座 | 轨道炮的重型基座。 |
| `Things/Building/Submarine/Spotlight_Housing` | 1.5x1.5 瓦片 | 建筑 | 主动聚光灯的旋转灯头外壳。 |

---

## 4. 装备与武器 (Apparel & Weapons)
小人穿着的潜水装备和个人防身武器。

| 资源路径 | 尺寸建议 | 类别 | 用途说明 |
| :--- | :--- | :--- | :--- |
| `Things/Pawn/Humanlike/Apparel/DivingSuit/DivingSuit` | RimWorld服装规范 | 服装 | 标准抗压潜水服（包括身体和头盔）。 |
| `Things/Pawn/Humanlike/Apparel/DivingSuitAdvanced/DivingSuitAdvanced`| RimWorld服装规范 | 服装 | 工程师/深渊潜水服。外观更具科技感和重甲感。 |
| `Things/Item/Equipment/OxygenTank` | 单件物品规范 | 腰带/物品 | 高压氧气罐。显示在腰间。 |
| `Things/Item/Weapon/Submarine/EngineerWrench`| 单件物品规范 | 武器/工具 | 工程扳手。又大又沉。 |
| `Things/Item/Weapon/Submarine/BoardingAxe` | 单件物品规范 | 武器/工具 | 登船斧。(路径在定义中，之前未特别列出但需补充) |
| `Things/Item/Resource/FuelRod` | 单件物品规范 | 资源/杂项 | 铀燃料棒（已被替换为Chemfuel，若后续还原需准备）。 |

---

## 5. 深海巨兽 (Leviathans & Creatures)
这是需要导入大尺寸图集或 Unity AssetBundle 的核心生物资产。

| 资源路径 | 尺寸建议 | 类别 | 用途说明 |
| :--- | :--- | :--- | :--- |
| `Things/Pawn/Leviathan/Endworm_Placeholder` | 大于 512x512 | 多格贴图 | 末日蠕虫的基础贴图（如果不用 Unity 模型）。 |
| `Things/Pawn/Leviathan/VoidLeviathan_Placeholder` | 大于 512x512 | 多格贴图 | 虚空利维坦的基础贴图，建议设计成半透明样式。 |

---

## 6. 特殊 UI 与特效 (UI & Effects)
用于声呐雷达界面和聚光灯效果的美术件。

| 资源路径 | 尺寸建议 | 类别 | 用途说明 |
| :--- | :--- | :--- | :--- |
| `UI/Icons/TurretLink` | 64x64 | Gizmo图标 | 火控台的“链接外部炮塔”指令按钮。 |
| `UI/Icons/QuestIcon` | 64x64 | Gizmo图标 | 任务终端的“接受合同”指令按钮。 |
| `Things/Special/SpotlightBeam` | 光束贴图 | Shader | 用于聚光灯的 Additive 材质，呈现出圆锥形的雾气光束感。 |
| `Terrains/Surfaces/SubmarinePlating` | 64x64 循环 | 地形贴图 | 潜艇甲板（物理钢/钨钢）。必须是无缝贴图。 |

> **提示**：除了上述纹理，如果您之前定义的 `Barotrauma_Quest_...` 和声呐逻辑中包含对原版音频的引用（如未定义的 `Sound_SonarPing`，`Sound_EndwormRoar`），也请在 `Sounds/` 目录下准备对应的 `.wav` 或 `.ogg` 格式音效文件并配置 XML。