using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FreeSR.Gateserver.Manager.Enums.AffixEnum;

namespace FreeSR.Gateserver.Manager.Factory
{
    internal class RelicFactory
    {
        public static BattleRelic craftRelic(uint relicId, uint level, uint mainAffix, Dictionary<uint, uint> subAffixData)    //<subAffixId, Step/Percentage>
        {
            List<RelicAffix> subAffixes = new List<RelicAffix>();
            float stepValue;
            if (subAffixData.Count > 4)
            {
                return new BattleRelic
                {
                    Id = relicId,
                    Level = level,
                    MainAffixId = mainAffix,
                    SubAffixLists = subAffixes.GetRange(0, 4)
                };
            }
            else
            {
                foreach (var affixKV in subAffixData)
                {
                    subAffixes.Add(new RelicAffix
                    {
                        AffixId = affixKV.Key,
                        Step = (uint)calculateSteps(affixKV.Value),
                    });
                }
                return new BattleRelic
                {
                    Id = relicId,
                    Level = level,
                    MainAffixId = mainAffix,
                    SubAffixLists = subAffixes,
                };
            }
        }
        public static BattleRelic fromString(string str)
        {
            string[] tokens = str.Split(" ");

            return new BattleRelic { };
        }
        public static int calculateSteps(uint percentage)
        {
            float stepValue;
            switch (percentage)
            {
                case (uint)Affixes.sub_CR:
                    stepValue = 0.32f;
                    break;
                case (uint)Affixes.sub_ATKPercent:
                    stepValue = 0.43f;
                    break;
                case (uint)Affixes.sub_HPPercent:
                    stepValue = 0.43f;
                    break;
                case (uint)Affixes.sub_EHR:
                    stepValue = 0.43f;
                    break;
                case (uint)Affixes.sub_ERES:
                    stepValue = 0.43f;
                    break;
                case (uint)Affixes.sub_CD:
                    stepValue = 0.63f;
                    break;
                case (uint)Affixes.sub_BE:
                    stepValue = 0.63f;
                    break;
                case (uint)Affixes.sub_SPD:
                    stepValue = 1f;
                    break;
                case (uint)Affixes.sub_ATK:
                    stepValue = 21f;
                    break;
                case (uint)Affixes.sub_DEF:
                    stepValue = 21f;
                    break;
                case (uint)Affixes.sub_HP:
                    stepValue = 42f;
                    break;
                default:
                    stepValue = 1f;
                    break;
            }
            uint uintValue = percentage;
            int intValue = (int)uintValue;
            float result = intValue / stepValue;
            int steps = (int)Math.Ceiling(result);
            return steps;
        }
    }
}
