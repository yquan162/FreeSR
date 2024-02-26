using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreeSR.Gateserver.Manager.Enums
{
    internal class AffixEnum
    {
        public enum Affixes : uint
        {
            sub_HP = 1,
            sub_ATK = 2,
            sub_DEF = 3,
            sub_HPPercent = 4,
            sub_ATKPercent = 5,
            sub_DEFPercent = 6,
            sub_SPD = 7,
            sub_CR = 8,
            sub_CD = 9,
            sub_EHR = 10,
            sub_ERES = 11,
            sub_BE = 12,
            main_BodyHPP = 1,
            main_HandATK = 1,
            main_HeadHP = 1,
            main_BodyATKP = 2,
            main_BodyDEFP = 3,
            main_BodyCR = 4,
            main_BodyCD = 5,
            main_BodyOutgoingHeal = 6,
            main_BodyEHR = 7,
            main_ShoesHPP = 1,
            main_ShoesATKP = 2,
            main_ShoesDEFP = 3,
            main_ShoesSPD = 4,
            main_PlanarHPP = 1,
            main_PlanarATKP = 2,
            main_PlanarDEFP = 3,
            main_PlanarPHYS = 4,
            main_PlanarFIRE = 5,
            main_PlanarICE = 6,
            main_PlanarELEC = 7,
            main_PlanarWIND = 8,
            main_PlanarQUA = 9,
            main_PlanarIMG = 10,
            main_RopeBE = 1,
            main_RopeEnergy = 2,
            main_RopeHPP = 3,
            main_RopeATKP = 4,
            main_RopeDEFP = 5,
        }
    }
}
