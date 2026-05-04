using Verse;
using RimWorld;
using System.Collections.Generic;
using UnityEngine;

namespace RimDive
{
    public class Building_QuestTerminal : Building
    {
        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (var g in base.GetGizmos())
            {
                yield return g;
            }

            yield return new Command_Action
            {
                defaultLabel = "查看深海合同",
                defaultDesc = "开启终端，浏览深海联盟提供的最新合同任务。",
                icon = ContentFinder<Texture2D>.Get("UI/Icons/QuestIcon"),
                action = () => OpenQuestMenu()
            };
            }

            private void OpenQuestMenu()
            {
            List<FloatMenuOption> options = new List<FloatMenuOption>();

            options.Add(new FloatMenuOption("猎杀：末日蠕虫 (难度：极难)", () => GenerateContract("EndwormHunt")));
            options.Add(new FloatMenuOption("清理：被感染沉船 (难度：中等)", () => GenerateContract("WreckCleanup")));
            options.Add(new FloatMenuOption("搜救：失踪的潜艇 (难度：困难)", () => GenerateContract("SubmarineRescue")));

            Find.WindowStack.Add(new FloatMenu(options));
            }

            private void GenerateContract(string type)
            {
                // In 1.6, we use the QuestManager.
                // Simplified logic: Generate a site on the world map.
                Messages.Message("合同已接受。导航数据已上传至潜艇系统。", MessageTypeDefOf.TaskCompletion);
            }
    }
}