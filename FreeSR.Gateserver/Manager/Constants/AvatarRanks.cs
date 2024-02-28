using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FreeSR.Gateserver.Manager.Enums.AvatarEnum;

namespace FreeSR.Gateserver.Manager.Constants
{
    internal class AvatarRanks
    {
        private static Dictionary<uint, uint> avatarsEidolons = new Dictionary<uint, uint>
        {
            { (uint)Avatars.March, 6 },
            { (uint)Avatars.DanHeng, 6 },
            { (uint)Avatars.Himeko, 6 },
            { (uint)Avatars.Welt, 6 },
            { (uint)Avatars.Kafka, 6 },
            { (uint)Avatars.SilverWolf, 6 },
            { (uint)Avatars.Arlan, 6 },
            { (uint)Avatars.Asta, 6 },
            { (uint)Avatars.Herta, 6 },
            { (uint)Avatars.Bronya, 6 },
            { (uint)Avatars.Seele, 6 },
            { (uint)Avatars.Serval, 6 },
            { (uint)Avatars.Gepard, 6 },
            { (uint)Avatars.Natasha, 6 },
            { (uint)Avatars.Pela, 6 },
            { (uint)Avatars.Clara, 6 },
            { (uint)Avatars.Sampo, 6 },
            { (uint)Avatars.Hook, 6 },
            { (uint)Avatars.Lynx, 6 },
            { (uint)Avatars.Luka, 6 },
            { (uint)Avatars.Topaz, 6 },
            { (uint)Avatars.Qingque, 6 },
            { (uint)Avatars.Tingyun, 6 },
            { (uint)Avatars.Luocha, 6 },
            { (uint)Avatars.JingYuan, 6 },
            { (uint)Avatars.Blade, 6 },
            { (uint)Avatars.Sushang, 6 },
            { (uint)Avatars.Yukong, 6 },
            { (uint)Avatars.FuXuan, 2 },
            { (uint)Avatars.Yanqing, 6 },
            { (uint)Avatars.Guinaifen, 6 },
            { (uint)Avatars.Bailu, 6 },
            { (uint)Avatars.Jingliu, 6 },
            { (uint)Avatars.DanHengIL, 6 },
            { (uint)Avatars.Xueyi, 6 },
            { (uint)Avatars.Hanya, 6 },
            { (uint)Avatars.Huohuo, 6 },
            { (uint)Avatars.Gallagher, 6 },
            { (uint)Avatars.Argenti, 6 },
            { (uint)Avatars.RuanMei, 6 },
            { (uint)Avatars.DrRatio, 6 },
            { (uint)Avatars.Aventurine, 0 },
            { (uint)Avatars.Sparkle, 4 },
            { (uint)Avatars.BlackSwan, 2 },
            { (uint)Avatars.Acheron, 6 },
            { (uint)Avatars.Misha, 6 },

        };
        public static uint getRank(uint avatarId)
        {
            uint value;
            return avatarsEidolons.TryGetValue(avatarId, out value) ? value : 6;
        }
    }
}
