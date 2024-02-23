using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreeSR.Gateserver.Manager.Factory
{
    internal class EquipmentFactory
    {
        public static BattleEquipment craftEquipment(uint equipId, uint level, uint superimposition)
        {
            return new BattleEquipment
            {
                Id = equipId,
                Level = level,
                Rank = superimposition,
                Promotion = 6
            };
        }
    }
}
