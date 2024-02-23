using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreeSR.Gateserver.Manager
{
    internal class AvatarRelicContainer
    {
        public List<BattleRelic> battleRelics;
        public BattleEquipment equipment;
        public AvatarRelicContainer()
        {
            this.battleRelics = new List<BattleRelic>();
            this.equipment = new BattleEquipment() { };
        }
        public void putRelic(BattleRelic battleRelic)
        {
            this.battleRelics.Add(battleRelic);
        }
        public void setEquipment(BattleEquipment equipment)
        {
            this.equipment = equipment;
        }
        public BattleEquipment getEquipment() { return this.equipment;}
        public BattleRelic getRelic(int pos)
        {
            return this.battleRelics[pos];
        }
        public List<BattleRelic> getRelicsAsList()
        {
            return this.battleRelics;
        }
    }
}
