using FreeSR.Gateserver.Manager.Enums;
using FreeSR.Gateserver.Manager.Factory;
using MongoDB.Driver;
using MongoDB.Bson;
using static FreeSR.Gateserver.Manager.Enums.AffixEnum;
using static FreeSR.Gateserver.Manager.Enums.AvatarEnum;
using static FreeSR.Gateserver.Manager.Enums.LightConeEnum;


namespace FreeSR.Gateserver.Manager.Constants
{
    internal class AvatarRelics
    {
        AvatarRelicContainer MarchContain = new AvatarRelicContainer();
        AvatarRelicContainer DanHengContain = new AvatarRelicContainer();
        AvatarRelicContainer HimekoContain = new AvatarRelicContainer();
        AvatarRelicContainer WeltContain = new AvatarRelicContainer();
        AvatarRelicContainer KafkaContain = new AvatarRelicContainer();
        AvatarRelicContainer SilverWolfContain = new AvatarRelicContainer();
        AvatarRelicContainer ArlanContain = new AvatarRelicContainer();
        AvatarRelicContainer AstaContain = new AvatarRelicContainer();
        AvatarRelicContainer HertaContain = new AvatarRelicContainer();
        AvatarRelicContainer BronyaContain = new AvatarRelicContainer();
        AvatarRelicContainer SeeleContain = new AvatarRelicContainer();
        AvatarRelicContainer ServalContain = new AvatarRelicContainer();
        AvatarRelicContainer GepardContain = new AvatarRelicContainer();
        AvatarRelicContainer NatashaContain = new AvatarRelicContainer();
        AvatarRelicContainer PelaContain = new AvatarRelicContainer();
        AvatarRelicContainer ClaraContain = new AvatarRelicContainer();
        AvatarRelicContainer SampoContain = new AvatarRelicContainer();
        AvatarRelicContainer HookContain = new AvatarRelicContainer();
        AvatarRelicContainer LynxContain = new AvatarRelicContainer();
        AvatarRelicContainer LukaContain = new AvatarRelicContainer();
        AvatarRelicContainer TopazContain = new AvatarRelicContainer();
        AvatarRelicContainer QingqueContain = new AvatarRelicContainer();
        AvatarRelicContainer TingyunContain = new AvatarRelicContainer();
        AvatarRelicContainer LuochaContain = new AvatarRelicContainer();
        AvatarRelicContainer JingYuanContain = new AvatarRelicContainer();
        AvatarRelicContainer BladeContain = new AvatarRelicContainer();
        AvatarRelicContainer SushangContain = new AvatarRelicContainer();
        AvatarRelicContainer YukongContain = new AvatarRelicContainer();
        AvatarRelicContainer FuXuanContain = new AvatarRelicContainer();
        AvatarRelicContainer YanqingContain = new AvatarRelicContainer();
        AvatarRelicContainer GuinaifenContain = new AvatarRelicContainer();
        AvatarRelicContainer BailuContain = new AvatarRelicContainer();
        AvatarRelicContainer JingliuContain = new AvatarRelicContainer();
        AvatarRelicContainer DanHengILContain = new AvatarRelicContainer();
        AvatarRelicContainer XueyiContain = new AvatarRelicContainer();
        AvatarRelicContainer HanyaContain = new AvatarRelicContainer();
        AvatarRelicContainer HuohuoContain = new AvatarRelicContainer();
        AvatarRelicContainer GallagherContain = new AvatarRelicContainer();
        AvatarRelicContainer ArgentiContain = new AvatarRelicContainer();
        AvatarRelicContainer RuanMeiContain = new AvatarRelicContainer();
        AvatarRelicContainer DrRatioContain = new AvatarRelicContainer();
        AvatarRelicContainer AventurineContain = new AvatarRelicContainer();
        AvatarRelicContainer SparkleContain = new AvatarRelicContainer();
        AvatarRelicContainer BlackSwanContain = new AvatarRelicContainer();
        AvatarRelicContainer AcheronContain = new AvatarRelicContainer();
        AvatarRelicContainer MishaContain = new AvatarRelicContainer();
        AvatarRelicContainer defaultContain = new AvatarRelicContainer();
        Dictionary<uint, AvatarRelicContainer> avatarContainers;

        public AvatarRelics()
        {
            avatarContainers = new Dictionary<uint, AvatarRelicContainer> //dictionary declaration
        {
            { (uint)Avatars.March, MarchContain },
            { (uint)Avatars.DanHeng, DanHengContain },
            { (uint)Avatars.Himeko, HimekoContain },
            { (uint)Avatars.Welt, WeltContain },
            { (uint)Avatars.Kafka, KafkaContain },
            { (uint)Avatars.SilverWolf, SilverWolfContain },
            { (uint)Avatars.Arlan, ArlanContain },
            { (uint)Avatars.Asta, AstaContain },
            { (uint)Avatars.Herta, HertaContain },
            { (uint)Avatars.Bronya, BronyaContain },
            { (uint)Avatars.Seele, SeeleContain },
            { (uint)Avatars.Serval, ServalContain },
            { (uint)Avatars.Gepard, GepardContain },
            { (uint)Avatars.Natasha, NatashaContain },
            { (uint)Avatars.Pela, PelaContain },
            { (uint)Avatars.Clara, ClaraContain },
            { (uint)Avatars.Sampo, SampoContain },
            { (uint)Avatars.Hook, HookContain },
            { (uint)Avatars.Lynx, LynxContain },
            { (uint)Avatars.Luka, LukaContain },
            { (uint)Avatars.Topaz, TopazContain },
            { (uint)Avatars.Qingque, QingqueContain },
            { (uint)Avatars.Tingyun, TingyunContain },
            { (uint)Avatars.Luocha, LuochaContain },
            { (uint)Avatars.JingYuan, JingYuanContain },
            { (uint)Avatars.Blade, BladeContain },
            { (uint)Avatars.Sushang, SushangContain },
            { (uint)Avatars.Yukong, YukongContain },
            { (uint)Avatars.FuXuan, FuXuanContain },
            { (uint)Avatars.Yanqing, YanqingContain },
            { (uint)Avatars.Guinaifen, GuinaifenContain },
            { (uint)Avatars.Bailu, BailuContain },
            { (uint)Avatars.Jingliu, JingliuContain },
            { (uint)Avatars.DanHengIL, DanHengILContain },
            { (uint)Avatars.Xueyi, XueyiContain },
            { (uint)Avatars.Hanya, HanyaContain },
            { (uint)Avatars.Huohuo, HuohuoContain },
            { (uint)Avatars.Gallagher, GallagherContain },
            { (uint)Avatars.Argenti, ArgentiContain },
            { (uint)Avatars.RuanMei, RuanMeiContain },
            { (uint)Avatars.DrRatio, DrRatioContain },
            { (uint)Avatars.Aventurine, AventurineContain },
            { (uint)Avatars.Sparkle, SparkleContain },
            { (uint)Avatars.BlackSwan, BlackSwanContain },
            { (uint)Avatars.Acheron, AcheronContain },
            { (uint)Avatars.Misha, MishaContain },
        };
            //define light cones
            AcheronContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.AlongthePassingShore, 80, 1));
            ArgentiContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.AnInstantBeforeAGaze, 80, 1));
            ArlanContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.TheUnreachableSide, 80, 1));
            AstaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.PastSelfinMirror, 80, 1));
            AventurineContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.InherentlyUnjustDestiny, 80, 1));
            BlackSwanContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.ReforgedRemembrance, 80, 1));
            BailuContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.NightofFright, 80, 1));
            BladeContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.TheUnreachableSide, 80, 1));
            BronyaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.ButtheBattleIsntOver, 80, 1));
            ClaraContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.TheUnreachableSide, 80, 1));
            DanHengContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.IntheNight, 80, 1));
            DanHengILContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.BrighterThantheSun, 80, 1));
            DrRatioContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.BaptismofPureThought, 80, 1));
            FuXuanContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.SheAlreadyShutHerEyes, 80, 1));
            GallagherContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.ConcertforTwo, 80, 1));
            GepardContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.MomentofVictory, 80, 1));
            GuinaifenContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.GoodNightandSleepWell, 80, 5));
            HanyaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.MemoriesofthePast, 80, 5));
            HertaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.TheBirthoftheSelf, 80, 5));
            HimekoContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.NightontheMilkyWay, 80, 1));
            HookContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.BrighterThantheSun, 80, 1));
            HuohuoContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.NightofFright, 80, 1));
            JingYuanContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.BeforeDawn, 80, 1));
            JingliuContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.IShallBeMyOwnSword, 80, 1));
            KafkaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.PatienceIsAllYouNeed, 80, 1));
            LukaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.GoodNightandSleepWell, 80, 5));
            LuochaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.EchoesoftheCoffin, 80, 1));
            LynxContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.NightofFright, 80, 1));
            MarchContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.MomentofVictory, 80, 1));
            MishaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.OntheFallofanAeon, 80, 5));
            NatashaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.NightofFright, 80, 1));
            PelaContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.ResolutionShinesAsPearlsofSweat, 80, 5));
            QingqueContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.NightontheMilkyWay, 80, 1));
            RuanMeiContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.PastSelfinMirror, 80, 1));
            SampoContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.GoodNightandSleepWell, 80, 5));
            SeeleContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.IntheNight, 80, 1));
            ServalContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.NightontheMilkyWay, 80, 1));
            SilverWolfContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.ResolutionShinesAsPearlsofSweat, 80, 5));
            SparkleContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.EarthlyEscapade, 80, 1));
            SushangContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.Swordplay, 80, 5));
            TingyunContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.DanceDanceDance, 80, 5));
            TopazContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.WorrisomeBlissful, 80, 1));
            WeltContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.IncessantRain, 80, 1));
            XueyiContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.OntheFallofanAeon, 80, 5));
            YanqingContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.IntheNight, 80, 1));
            YukongContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.PlanetaryRendezvous, 80, 5));
            defaultContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.OntheFallofanAeon, 80, 5));



            //define acheron relics
            /*putRelic(RelicFactory.craftRelic((uint)Relics, 15, (uint)Affixes., new Dictionary<uint, double>
        {
            {(uint)Affixes., },
            {(uint)Affixes., },
            {(uint)Affixes., },
            {(uint)Affixes., }
        }));*/
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Relics.Pioneer_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 59},
            {(uint)Affixes.sub_DEF, 16},
            {(uint)Affixes.sub_CD, 7},
            {(uint)Affixes.sub_CR, 12}
        }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Relics.Pioneer_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_SPD, 6},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_CD, 11}
        }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Relics.Pioneer_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 33},
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_CR, 15},
            {(uint)Affixes.sub_BE, 7}
        }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Relics.Pioneer_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 16},
            {(uint)Affixes.sub_HPPercent, 9},
            {(uint)Affixes.sub_CR, 12},
            {(uint)Affixes.sub_BE, 6}
        }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarELEC, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 61},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_CR, 7},
            {(uint)Affixes.sub_CD, 19}
        }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_SPD, 3},
            {(uint)Affixes.sub_CR, 15},
            {(uint)Affixes.sub_CD, 12}
        }));
            //define black swan relics
            BlackSwanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 10},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_EHR, 9},
            {(uint)Affixes.sub_ERES, 9}
        }));
            BlackSwanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_EHR, 16},
            {(uint)Affixes.sub_ERES, 7},
            {(uint)Affixes.sub_BE, 6}
        }));
            BlackSwanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Body_5star, 15, (uint)Affixes.main_BodyATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 80},
            {(uint)Affixes.sub_DEFPercent, 6},
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_EHR, 8}
        }));
            BlackSwanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_SPD, 3},
            {(uint)Affixes.sub_EHR, 16}
        }));
            BlackSwanContain.putRelic(RelicFactory.craftRelic((uint)Planar.IPC_Planar_5star, 15, (uint)Affixes.main_PlanarWIND, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_ATKPercent, 8},
            {(uint)Affixes.sub_SPD, 13},
            {(uint)Affixes.sub_ERES, 4}
        }));
            BlackSwanContain.putRelic(RelicFactory.craftRelic((uint)Planar.IPC_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 5},
            {(uint)Affixes.sub_EHR, 13},
            {(uint)Affixes.sub_ERES, 5},
            {(uint)Affixes.sub_BE, 17}
        }));
            //define sparkle relics
            SparkleContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 13},
            {(uint)Affixes.sub_DEFPercent, 5},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CD, 18}
        }));
            SparkleContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_SPD, 10},
            {(uint)Affixes.sub_CR, 4},
            {(uint)Affixes.sub_CD, 17}
        }));
            SparkleContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 33},
            {(uint)Affixes.sub_ATK, 69},
            {(uint)Affixes.sub_HPPercent, 5},
            {(uint)Affixes.sub_SPD, 4}
        }));
            SparkleContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 12},
            {(uint)Affixes.sub_ATKPercent, 5},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 18}
        }));
            SparkleContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Planar_5star, 15, (uint)Affixes.main_PlanarDEFP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 21},
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_CD, 6},
            {(uint)Affixes.sub_ERES, 15}
        }));
            SparkleContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_DEFPercent, 5},
            {(uint)Affixes.sub_SPD, 11},
            {(uint)Affixes.sub_BE, 6}
        }));
            //define fu xuan relics
            FuXuanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 42},
            {(uint)Affixes.sub_HPPercent, 12},
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_SPD, 4}
        }));
            FuXuanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_SPD, 9},
            {(uint)Affixes.sub_CD, 6},
            {(uint)Affixes.sub_BE, 11}
        }));
            FuXuanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Body_5star, 15, (uint)Affixes.main_BodyHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 40},
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_SPD, 6}
        }));
            FuXuanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Shoe_5star, 15, (uint)Affixes.main_ShoesHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 35},
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_SPD, 6},
            {(uint)Affixes.sub_HP, 38}
        }));
            FuXuanContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Planar_5star, 15, (uint)Affixes.main_PlanarHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEFPercent, 5},
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_EHR, 12},
            {(uint)Affixes.sub_ERES, 8}
        }));
            FuXuanContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Rope_5star, 15, (uint)Affixes.main_RopeHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 38},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_BE, 12},
            {(uint)Affixes.sub_ERES, 12}
        }));
            //define aventurine relics
            AventurineContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 38},
            {(uint)Affixes.sub_SPD, 3},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 23}
        }));
            AventurineContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 25}
        }));
            AventurineContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_EHR, 12}
        }));
            AventurineContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 80},
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_CR, 10},
            {(uint)Affixes.sub_CD, 11}
        }));
            AventurineContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarDEFP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 5},
            {(uint)Affixes.sub_ATKPercent, 17},
            {(uint)Affixes.sub_CD, 7},
            {(uint)Affixes.sub_EHR, 9}
        }));
            AventurineContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeDEFP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_DEF, 16},
            {(uint)Affixes.sub_CD, 24},
            {(uint)Affixes.sub_EHR, 8}
        }));
            //define argenti relics
            ArgentiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 40},
            {(uint)Affixes.sub_ATKPercent, 7},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 12}
        }));
            ArgentiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 5},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_EHR, 4}
        }));
            ArgentiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_CR, 12},
            {(uint)Affixes.sub_EHR, 4}
        }));
            ArgentiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 38},
            {(uint)Affixes.sub_ATKPercent, 8},
            {(uint)Affixes.sub_CR, 4},
            {(uint)Affixes.sub_CD, 25}
        }));
            ArgentiContain.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Planar_5star, 15, (uint)Affixes.main_PlanarPHYS, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 21},
            {(uint)Affixes.sub_DEF, 38},
            {(uint)Affixes.sub_ATKPercent, 7},
            {(uint)Affixes.sub_CR, 13}
        }));
            ArgentiContain.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_HPPercent, 12},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 17}
        }));
            //define ruan mei relics
            RuanMeiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 16},
            {(uint)Affixes.sub_SPD, 9},
            {(uint)Affixes.sub_EHR, 9},
            {(uint)Affixes.sub_BE, 11}
        }));
            RuanMeiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 6},
            {(uint)Affixes.sub_EHR, 7},
            {(uint)Affixes.sub_ERES, 9},
            {(uint)Affixes.sub_BE, 12}
        }));
            RuanMeiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Body_5star, 15, (uint)Affixes.main_BodyHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 6},
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_EHR, 5},
            {(uint)Affixes.sub_ERES, 9}
        }));
            RuanMeiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 21},
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_BE, 19}
        }));
            RuanMeiContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Planar_5star, 15, (uint)Affixes.main_PlanarHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEFPercent, 11},
            {(uint)Affixes.sub_SPD, 9},
            {(uint)Affixes.sub_EHR, 4},
            {(uint)Affixes.sub_ERES, 5}
        }));
            RuanMeiContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 38},
            {(uint)Affixes.sub_ATK, 19},
            {(uint)Affixes.sub_DEFPercent, 9},
            {(uint)Affixes.sub_BE, 24}
        }));
            //define huohuo relics
            HuohuoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Passerby_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 9},
            {(uint)Affixes.sub_DEFPercent, 5},
            {(uint)Affixes.sub_SPD, 6},
            {(uint)Affixes.sub_ERES, 8}
        }));
            HuohuoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 17},
            {(uint)Affixes.sub_DEFPercent, 5},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_BE, 11}
        }));
            HuohuoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyOutgoingHeal, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 80},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_ERES, 8},
            {(uint)Affixes.sub_BE, 17}
        }));
            HuohuoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Passerby_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 38},
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_EHR, 12}
        }));
            HuohuoContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Planar_5star, 15, (uint)Affixes.main_PlanarHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 80},
            {(uint)Affixes.sub_DEF, 61},
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_ERES, 4}
        }));
            HuohuoContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Rope_5star, 15, (uint)Affixes.main_RopeHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_ATK, 38},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_BE, 17}
        }));
            //define arlan relics
            ArlanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 40},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 13}
        }));
            ArlanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 5},
            {(uint)Affixes.sub_DEFPercent, 11},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CR, 13}
        }));
            ArlanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 8},
            {(uint)Affixes.sub_DEFPercent, 9},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_ERES, 4}
        }));
            ArlanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_ATK, 50},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 24}
        }));
            ArlanContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 15, (uint)Affixes.main_PlanarELEC, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 7},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_CR, 10},
            {(uint)Affixes.sub_ERES, 9}
        }));
            ArlanContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 16},
            {(uint)Affixes.sub_HPPercent, 11},
            {(uint)Affixes.sub_CR, 7},
            {(uint)Affixes.sub_CD, 19}
        }));
            //define asta relics
            AstaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_EHR, 8},
            {(uint)Affixes.sub_BE, 12}
        }));
            AstaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 84},
            {(uint)Affixes.sub_ATKPercent, 8},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_SPD, 4}
        }));
            AstaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Body_5star, 15, (uint)Affixes.main_BodyHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 42},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_BE, 11}
        }));
            AstaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_BE, 24}
        }));
            AstaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Talia_Planar_5star, 15, (uint)Affixes.main_PlanarATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 71},
            {(uint)Affixes.sub_ATK, 40},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_SPD, 4}
        }));
            AstaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Talia_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 11},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 6},
            {(uint)Affixes.sub_EHR, 9}
        }));
            //define bailu relics
            BailuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CD, 18},
            {(uint)Affixes.sub_BE, 11}
        }));
            BailuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 122},
            {(uint)Affixes.sub_HPPercent, 9},
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_CR, 4}
        }));
            BailuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_EHR, 12}
        }));
            BailuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Shoe_5star, 15, (uint)Affixes.main_ShoesHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEFPercent, 6},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_ERES, 12}
        }));
            BailuContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Planar_5star, 15, (uint)Affixes.main_PlanarHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEFPercent, 20},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_EHR, 5},
            {(uint)Affixes.sub_BE, 11}
        }));
            BailuContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Rope_5star, 15, (uint)Affixes.main_RopeHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 110},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_ERES, 4}
        }));
            //define blade relics
            BladeContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 11}
        }));
            BladeContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 9},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_BE, 12}
        }));
            BladeContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 35},
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_CR, 11},
            {(uint)Affixes.sub_EHR, 4}
        }));
            BladeContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 17},
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 11}
        }));
            BladeContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarWIND, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_CR, 12},
            {(uint)Affixes.sub_ERES, 4},
            {(uint)Affixes.sub_BE, 6}
        }));
            BladeContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 76},
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_CD, 29}
        }));
            //define bronya relics
            BronyaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_BE, 18},
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_ATKPercent, 5}
        }));
            BronyaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 18},
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_HP, 76}
        }));
            BronyaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 10},
            {(uint)Affixes.sub_DEF, 16},
            {(uint)Affixes.sub_ERES, 8},
            {(uint)Affixes.sub_HP, 42}
        }));
            BronyaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 19},
            {(uint)Affixes.sub_EHR, 4},
            {(uint)Affixes.sub_BE, 17},
            {(uint)Affixes.sub_ATK, 38}
        }));
            BronyaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Planar_5star, 15, (uint)Affixes.main_PlanarHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 19},
            {(uint)Affixes.sub_ERES, 9},
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_DEF, 38}
        }));
            BronyaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 23},
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_SPD, 3},
            {(uint)Affixes.sub_HP, 84}
        }));
            //define clara relics
            ClaraContain.putRelic(RelicFactory.craftRelic((uint)Relics.Champion_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 24},
            {(uint)Affixes.sub_ERES, 9},
            {(uint)Affixes.sub_EHR, 4},
            {(uint)Affixes.sub_ATKPercent, 5}
        }));
            ClaraContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 12},
            {(uint)Affixes.sub_ERES, 4},
            {(uint)Affixes.sub_CD, 13},
            {(uint)Affixes.sub_HPPercent, 8}
        }));
            ClaraContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 8},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_EHR, 4},
            {(uint)Affixes.sub_HP, 84}
        }));
            ClaraContain.putRelic(RelicFactory.craftRelic((uint)Relics.Champion_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_BE, 13},
            {(uint)Affixes.sub_CD, 12},
            {(uint)Affixes.sub_DEFPercent, 11}
        }));
            ClaraContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarPHYS, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_EHR, 12},
            {(uint)Affixes.sub_ATK, 16}
        }));
            ClaraContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_CD, 22},
            {(uint)Affixes.sub_HP, 38}
        }));
            //define dan heng relics
            DanHengContain.putRelic(RelicFactory.craftRelic((uint)Relics.Eagle_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 12},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 13}
        }));
            DanHengContain.putRelic(RelicFactory.craftRelic((uint)Relics.Eagle_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 38},
            {(uint)Affixes.sub_ATKPercent, 8},
            {(uint)Affixes.sub_CR, 7},
            {(uint)Affixes.sub_CD, 11}
        }));
            DanHengContain.putRelic(RelicFactory.craftRelic((uint)Relics.Eagle_Body_5star, 15, (uint)Affixes.main_BodyCR, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 61},
            {(uint)Affixes.sub_DEFPercent, 5},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CD, 13}
        }));
            DanHengContain.putRelic(RelicFactory.craftRelic((uint)Relics.Eagle_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_EHR, 9}
        }));
            DanHengContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 15, (uint)Affixes.main_PlanarWIND, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 76},
            {(uint)Affixes.sub_ATKPercent, 12},
            {(uint)Affixes.sub_SPD, 6},
            {(uint)Affixes.sub_CD, 6}
        }));
            DanHengContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 19},
            {(uint)Affixes.sub_SPD, 9},
            {(uint)Affixes.sub_CD, 19},
            {(uint)Affixes.sub_EHR, 5}
        }));
            //define dan heng il relics
            DanHengILContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 7},
            {(uint)Affixes.sub_CR, 10},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_BE, 6}
        }));
            DanHengILContain.putRelic(RelicFactory.craftRelic((uint)Relics.Wastelander_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_CR, 13},
            {(uint)Affixes.sub_BE, 11}
        }));
            DanHengILContain.putRelic(RelicFactory.craftRelic((uint)Relics.Wastelander_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_CR, 11},
            {(uint)Affixes.sub_EHR, 4},
            {(uint)Affixes.sub_BE, 13}
        }));
            DanHengILContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 33},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_CR, 13},
            {(uint)Affixes.sub_EHR, 4}
        }));
            DanHengILContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 15, (uint)Affixes.main_PlanarIMG, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 61},
            {(uint)Affixes.sub_HPPercent, 5},
            {(uint)Affixes.sub_DEFPercent, 5},
            {(uint)Affixes.sub_CD, 18}
        }));
            DanHengILContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_CD, 6},
            {(uint)Affixes.sub_EHR, 4},
            {(uint)Affixes.sub_BE, 13}
        }));
            //define dr ratio relics
            DrRatioContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 13}
        }));
            DrRatioContain.putRelic(RelicFactory.craftRelic((uint)Relics.Wastelander_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEFPercent, 11},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 23},
            {(uint)Affixes.sub_ERES, 4}
        }));
            DrRatioContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 12},
            {(uint)Affixes.sub_ATKPercent, 5},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_CR, 6}
        }));
            DrRatioContain.putRelic(RelicFactory.craftRelic((uint)Relics.Wastelander_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEFPercent, 11},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_EHR, 4}
        }));
            DrRatioContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarIMG, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 76},
            {(uint)Affixes.sub_DEF, 42},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_CD, 12}
        }));
            DrRatioContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 18},
            {(uint)Affixes.sub_ERES, 4},
            {(uint)Affixes.sub_BE, 6}
        }));
            //define gallagher relics
            GallagherContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_EHR, 4},
            {(uint)Affixes.sub_BE, 19},
            {(uint)Affixes.sub_ATK, 21}
        }));
            GallagherContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_ERES, 9},
            {(uint)Affixes.sub_BE, 11},
            {(uint)Affixes.sub_HPPercent, 7}
        }));
            GallagherContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Body_5star, 15, (uint)Affixes.main_BodyOutgoingHeal, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 13},
            {(uint)Affixes.sub_EHR, 9},
            {(uint)Affixes.sub_BE, 12},
            {(uint)Affixes.sub_DEFPercent, 11}
        }));
            GallagherContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_ERES, 5},
            {(uint)Affixes.sub_CD, 12},
            {(uint)Affixes.sub_ATKPercent, 11}
        }));
            GallagherContain.putRelic(RelicFactory.craftRelic((uint)Planar.Talia_Planar_5star, 15, (uint)Affixes.main_PlanarHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_BE, 19},
            {(uint)Affixes.sub_HP, 38}
        }));
            GallagherContain.putRelic(RelicFactory.craftRelic((uint)Planar.Talia_Rope_5star, 15, (uint)Affixes.main_RopeBE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_ERES, 4},
            {(uint)Affixes.sub_EHR, 8},
            {(uint)Affixes.sub_DEFPercent, 10}
        }));
            //define gepard relics
            GepardContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_ERES, 12},
            {(uint)Affixes.sub_EHR, 8},
            {(uint)Affixes.sub_DEFPercent, 10}
        }));
            GepardContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_DEFPercent, 16},
            {(uint)Affixes.sub_EHR, 12},
            {(uint)Affixes.sub_HP, 42}
        }));
            GepardContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Body_5star, 15, (uint)Affixes.main_BodyEHR, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_BE, 6},
            {(uint)Affixes.sub_ATK, 55},
            {(uint)Affixes.sub_ERES, 16},
            {(uint)Affixes.sub_DEF, 19}
        }));
            GepardContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_DEFPercent, 9},
            {(uint)Affixes.sub_ERES, 8},
            {(uint)Affixes.sub_ATK, 35}
        }));
            GepardContain.putRelic(RelicFactory.craftRelic((uint)Planar.Belobog_Planar_5star, 15, (uint)Affixes.main_PlanarDEFP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_BE, 12},
            {(uint)Affixes.sub_CD, 18},
            {(uint)Affixes.sub_ATKPercent, 8}
        }));
            GepardContain.putRelic(RelicFactory.craftRelic((uint)Planar.Belobog_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_DEFPercent, 11},
            {(uint)Affixes.sub_EHR, 9},
            {(uint)Affixes.sub_HP, 101}
        }));
            //define guinaifen relics
            GuinaifenContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_EHR, 9},
            {(uint)Affixes.sub_ERES, 9}
        }));
            GuinaifenContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_SPD, 12},
            {(uint)Affixes.sub_EHR, 5}
        }));
            GuinaifenContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Body_5star, 15, (uint)Affixes.main_BodyATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 80},
            {(uint)Affixes.sub_EHR, 8},
            {(uint)Affixes.sub_ERES, 12},
            {(uint)Affixes.sub_BE, 6}
        }));
            GuinaifenContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 21},
            {(uint)Affixes.sub_CR, 7},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_EHR, 12}
        }));
            GuinaifenContain.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Planar_5star, 15, (uint)Affixes.main_PlanarFIRE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CD,7 },
            {(uint)Affixes.sub_EHR, 8},
            {(uint)Affixes.sub_ERES, 11}
        }));
            GuinaifenContain.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_EHR, 16},
            {(uint)Affixes.sub_ERES, 9}
        }));
            //define hanya relics
            HanyaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_ATKPercent, 8},
            {(uint)Affixes.sub_DEFPercent, 20},
            {(uint)Affixes.sub_SPD, 5}
        }));
            HanyaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_SPD, 11},
            {(uint)Affixes.sub_ATKPercent, 6},
            {(uint)Affixes.sub_EHR, 7}
        }));
            HanyaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyDEFP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_EHR, 11}
        }));
            HanyaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 9},
            {(uint)Affixes.sub_DEFPercent, 14},
            {(uint)Affixes.sub_ERES, 8},
            {(uint)Affixes.sub_BE, 12}
        }));
            HanyaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Belobog_Planar_5star, 15, (uint)Affixes.main_PlanarHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 9},
            {(uint)Affixes.sub_CR, 4},
            {(uint)Affixes.sub_ERES, 9},
            {(uint)Affixes.sub_BE, 13}
        }));
            HanyaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Belobog_Rope_5star, 15, (uint)Affixes.main_PlanarDEFP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 5},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_BE, 13}
        }));
            //define herta relics
            HertaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 59},
            {(uint)Affixes.sub_CR, 7},
            {(uint)Affixes.sub_CD, 19},
            {(uint)Affixes.sub_ERES, 4}
        }));
            HertaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 33},
            {(uint)Affixes.sub_CR, 7},
            {(uint)Affixes.sub_CD, 18},
            {(uint)Affixes.sub_BE, 12}
        }));
            HertaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_DEF, 40},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_ERES, 16}
        }));
            HertaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_CR, 14},
            {(uint)Affixes.sub_BE, 6}
        }));
            HertaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarICE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_ATKPercent, 12},
            {(uint)Affixes.sub_CD, 19},
            {(uint)Affixes.sub_EHR, 5}
        }));
            HertaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_DEFPercent, 11},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_CD, 11}
        }));
            //define himeko relics
            HimekoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 10},
            {(uint)Affixes.sub_EHR, 8},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_ATKPercent, 4}
        }));
            HimekoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 10},
            {(uint)Affixes.sub_BE, 6},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_DEFPercent, 9}
        }));
            HimekoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 12},
            {(uint)Affixes.sub_DEF, 38},
            {(uint)Affixes.sub_ATK, 21},
            {(uint)Affixes.sub_HP, 33}
        }));
            HimekoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 8},
            {(uint)Affixes.sub_EHR, 4},
            {(uint)Affixes.sub_CD, 18},
            {(uint)Affixes.sub_ERES, 5}
        }));
            HimekoContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarFIRE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 10},
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_ATK, 55}
        }));
            HimekoContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 8},
            {(uint)Affixes.sub_DEFPercent, 5},
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_DEF, 42}
        }));
            //define hook relics
            HookContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 16},
            {(uint)Affixes.sub_ATKPercent, 8},
            {(uint)Affixes.sub_CR, 12},
            {(uint)Affixes.sub_CD, 11}
        }));
            HookContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_CD, 6}
        }));
            HookContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_DEFPercent, 11},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_ERES, 4}
        }));
            HookContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 23},
            {(uint)Affixes.sub_EHR, 4}
        }));
            HookContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarFIRE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_CD, 20},
            {(uint)Affixes.sub_BE, 6}
        }));
            HookContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_CR, 15},
            {(uint)Affixes.sub_EHR, 9}
        }));
            //define jing yuan relics
            JingYuanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_CD, 24},
            {(uint)Affixes.sub_ERES, 4}
        }));
            JingYuanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_ATKPercent, 9},
            {(uint)Affixes.sub_CR, 12},
            {(uint)Affixes.sub_CD, 12}
        }));
            JingYuanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Body_5star, 15, (uint)Affixes.main_BodyCR, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_ATKPercent, 8},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_CD, 18}
        }));
            JingYuanContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_DEFPercent, 11},
            {(uint)Affixes.sub_CD, 22},
            {(uint)Affixes.sub_ERES, 5}
        }));
            JingYuanContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarELEC, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 21},
            {(uint)Affixes.sub_CD, 18},
            {(uint)Affixes.sub_EHR, 7},
            {(uint)Affixes.sub_BE, 11}
        }));
            JingYuanContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 42},
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_ERES, 5},
            {(uint)Affixes.sub_BE, 12}
        }));
            //define jingliu relics
            JingliuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_ERES, 9}
        }));
            JingliuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 38},
            {(uint)Affixes.sub_DEF, 57},
            {(uint)Affixes.sub_CD, 23},
            {(uint)Affixes.sub_ERES, 4}
        }));
            JingliuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 7},
            {(uint)Affixes.sub_ATKPercent, 12},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_EHR, 4}
        }));
            JingliuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 76},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CD, 17},
            {(uint)Affixes.sub_BE, 11}
        }));
            JingliuContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 15, (uint)Affixes.main_PlanarICE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 76},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 12},
            {(uint)Affixes.sub_BE, 11}
        }));
            JingliuContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 21},
            {(uint)Affixes.sub_DEFPercent, 11},
            {(uint)Affixes.sub_CD, 13},
            {(uint)Affixes.sub_BE, 17}
        }));
            //define kafka relics
            KafkaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 6},
            {(uint)Affixes.sub_ERES, 5},
            {(uint)Affixes.sub_BE, 11},
            {(uint)Affixes.sub_ATKPercent, 16}
        }));
            KafkaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_SPD, 9},
            {(uint)Affixes.sub_CD, 13},
            {(uint)Affixes.sub_BE, 6}
        }));
            KafkaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Body_5star, 15, (uint)Affixes.main_BodyATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_EHR, 4},
            {(uint)Affixes.sub_SPD, 10},
            {(uint)Affixes.sub_HPPercent, 5}
        }));
            KafkaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_ERES, 7},
            {(uint)Affixes.sub_EHR, 9},
            {(uint)Affixes.sub_DEFPercent, 10}
        }));
            KafkaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Planar_5star, 15, (uint)Affixes.main_PlanarELEC, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 5},
            {(uint)Affixes.sub_ERES, 7},
            {(uint)Affixes.sub_BE, 9},
            {(uint)Affixes.sub_ATKPercent, 10}
        }));
            KafkaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 10},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_BE, 6},
            {(uint)Affixes.sub_HP, 33}
        }));
            //define luka relics
            LukaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_CR, 4},
            {(uint)Affixes.sub_BE, 18}
        }));
            LukaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 4},
            {(uint)Affixes.sub_CR, 6},
            {(uint)Affixes.sub_ERES, 4},
            {(uint)Affixes.sub_BE, 22}
        }));
            LukaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 67},
            {(uint)Affixes.sub_HPPercent, 4},
            {(uint)Affixes.sub_EHR, 9},
            {(uint)Affixes.sub_BE, 18}
        }));
            LukaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 80},
            {(uint)Affixes.sub_ATKPercent, 5},
            {(uint)Affixes.sub_EHR, 12},
            {(uint)Affixes.sub_BE, 11}
        }));
            LukaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Talia_Planar_5star, 15, (uint)Affixes.main_PlanarATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 80},
            {(uint)Affixes.sub_HPPercent, 8},
            {(uint)Affixes.sub_DEFPercent, 10},
            {(uint)Affixes.sub_BE, 11}
        }));
            LukaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Talia_Rope_5star, 15, (uint)Affixes.main_RopeBE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_DEF, 42},
            {(uint)Affixes.sub_ATKPercent, 8},
            {(uint)Affixes.sub_EHR, 11}
        }));
            //define luocha relics
            LuochaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 11.2},
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_ERES, 3.4},
            {(uint)Affixes.sub_BE, 5.1}
        }));
            LuochaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 59},
            {(uint)Affixes.sub_DEFPercent, 4.8},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_ERES, 7.3}
        }));
            LuochaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyOutgoingHeal, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_HPPercent, 3.8},
            {(uint)Affixes.sub_DEFPercent, 8.6},
            {(uint)Affixes.sub_SPD, 10}
        }));
            LuochaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 21},
            {(uint)Affixes.sub_DEFPercent, 4.8},
            {(uint)Affixes.sub_CD, 16.8},
            {(uint)Affixes.sub_ERES, 15.9}
        }));
            LuochaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Planar_5star, 15, (uint)Affixes.main_PlanarATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 11.6},
            {(uint)Affixes.sub_DEFPercent, 4.8},
            {(uint)Affixes.sub_SPD, 6},
            {(uint)Affixes.sub_EHR, 7.3}
        }));
            LuochaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 11.2},
            {(uint)Affixes.sub_DEFPercent, 5.4},
            {(uint)Affixes.sub_ERES, 12},
            {(uint)Affixes.sub_BE, 6.4}
        }));
            //define lynx relics
            LynxContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_ATKPercent, 3.4},
            {(uint)Affixes.sub_ERES, 7.7},
            {(uint)Affixes.sub_DEFPercent, 15.1}
        }));
            LynxContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_ERES, 8.6},
            {(uint)Affixes.sub_BE, 5.8},
            {(uint)Affixes.sub_HPPercent, 7.3}
        }));
            LynxContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyOutgoingHeal, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 5.1},
            {(uint)Affixes.sub_ERES, 8.2},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_ATK, 35}
        }));
            LynxContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 6.4},
            {(uint)Affixes.sub_DEFPercent, 14.5},
            {(uint)Affixes.sub_ERES, 12},
            {(uint)Affixes.sub_DEF, 16}
        }));
            LynxContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Planar_5star, 15, (uint)Affixes.main_PlanarHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_BE, 11.6},
            {(uint)Affixes.sub_ERES, 7.7},
            {(uint)Affixes.sub_EHR, 8.6},
            {(uint)Affixes.sub_DEFPercent, 9.7}
        }));
            LynxContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_DEFPercent, 9.7},
            {(uint)Affixes.sub_BE, 12.3},
            {(uint)Affixes.sub_ATK, 40}
        }));
            //define march relics
            MarchContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 3.4},
            {(uint)Affixes.sub_DEFPercent, 15.1},
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_CR, 2.5}
        }));
            MarchContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_DEFPercent, 23.2},
            {(uint)Affixes.sub_EHR, 8.2},
            {(uint)Affixes.sub_BE, 6.4}
        }));
            MarchContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Body_5star, 15, (uint)Affixes.main_BodyOutgoingHeal, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4.3},
            {(uint)Affixes.sub_DEFPercent, 19.9},
            {(uint)Affixes.sub_CD, 12.3},
            {(uint)Affixes.sub_EHR, 4.3}
        }));
            MarchContain.putRelic(RelicFactory.craftRelic((uint)Relics.Knight_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 7.3},
            {(uint)Affixes.sub_ATKPercent, 7.3},
            {(uint)Affixes.sub_DEFPercent, 9.1},
            {(uint)Affixes.sub_BE, 11}
        }));
            MarchContain.putRelic(RelicFactory.craftRelic((uint)Planar.Belobog_Planar_5star, 15, (uint)Affixes.main_PlanarDEFP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 38},
            {(uint)Affixes.sub_HPPercent, 7.7},
            {(uint)Affixes.sub_SPD, 7.2},
            {(uint)Affixes.sub_CD, 5.8}
        }));
            MarchContain.putRelic(RelicFactory.craftRelic((uint)Planar.Belobog_Rope_5star, 15, (uint)Affixes.main_RopeDEFP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 40},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_EHR, 11.6},
            {(uint)Affixes.sub_BE, 5.1}
        }));
            //define misha relics
            MishaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEFPercent, 5.4},
            {(uint)Affixes.sub_CR, 12},
            {(uint)Affixes.sub_CD, 10.3},
            {(uint)Affixes.sub_ERES, 4.3}
        }));
            MishaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4.3},
            {(uint)Affixes.sub_ATKPercent, 7.7},
            {(uint)Affixes.sub_CR, 11.6},
            {(uint)Affixes.sub_ERES, 8.2}
        }));
            MishaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 57},
            {(uint)Affixes.sub_ATKPercent, 3.4},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CR, 6.1}
        }));
            MishaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 42},
            {(uint)Affixes.sub_CR, 3},
            {(uint)Affixes.sub_CD, 16.8},
            {(uint)Affixes.sub_BE, 10.3}
        }));
            MishaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarICE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 21},
            {(uint)Affixes.sub_ATKPercent, 4.3},
            {(uint)Affixes.sub_CD, 18.1},
            {(uint)Affixes.sub_EHR, 12}
        }));
            MishaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 19},
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_CR, 12.3},
            {(uint)Affixes.sub_CD, 11}
        }));
            //define natasha relics
            NatashaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 7.7},
            {(uint)Affixes.sub_CR, 3.2},
            {(uint)Affixes.sub_CD, 22},
            {(uint)Affixes.sub_BE, 6.4}
        }));
            NatashaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 38},
            {(uint)Affixes.sub_HPPercent, 11.6},
            {(uint)Affixes.sub_CR, 8.1},
            {(uint)Affixes.sub_CD, 12.3}
        }));
            NatashaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Body_5star, 15, (uint)Affixes.main_BodyOutgoingHeal, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 35},
            {(uint)Affixes.sub_ATKPercent, 10.8},
            {(uint)Affixes.sub_CD, 11.6},
            {(uint)Affixes.sub_EHR, 3.8}
        }));
            NatashaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 21},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_CR, 5.8},
            {(uint)Affixes.sub_CD, 24.6}
        }));
            NatashaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Planar_5star, 15, (uint)Affixes.main_PlanarPHYS, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8.2},
            {(uint)Affixes.sub_ATKPercent, 12.5},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CD, 5.8}
        }));
            NatashaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Rope_5star, 15, (uint)Affixes.main_RopeHPP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_CR, 6.1},
            {(uint)Affixes.sub_CD, 16.2},
            {(uint)Affixes.sub_EHR, 12.5}
        }));
            //define pela relics
            PelaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 21},
            {(uint)Affixes.sub_ATKPercent, 3.8},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_EHR, 18.5}
        }));
            PelaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_ATKPercent, 11.6},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 11.6}
        }));
            PelaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Body_5star, 15, (uint)Affixes.main_BodyCR, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 55},
            {(uint)Affixes.sub_ATKPercent, 4.3},
            {(uint)Affixes.sub_DEFPercent, 9.1},
            {(uint)Affixes.sub_EHR, 7.7}
        }));
            PelaContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 38},
            {(uint)Affixes.sub_CR, 8.7},
            {(uint)Affixes.sub_CD, 18.1},
            {(uint)Affixes.sub_BE, 12.3}
        }));
            PelaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 15, (uint)Affixes.main_PlanarICE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 21},
            {(uint)Affixes.sub_ATKPercent, 15.5},
            {(uint)Affixes.sub_DEFPercent, 4.8},
            {(uint)Affixes.sub_ERES, 8.6}
        }));
            PelaContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 21},
            {(uint)Affixes.sub_HPPercent, 11.2},
            {(uint)Affixes.sub_CR, 9.7},
            {(uint)Affixes.sub_EHR, 3.8}
        }));
            //define qingque relics
            QingqueContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 8.2},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 11.6},
            {(uint)Affixes.sub_BE, 5.8}
        }));
            QingqueContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4.3},
            {(uint)Affixes.sub_DEFPercent, 5.4},
            {(uint)Affixes.sub_CD, 32.4},
            {(uint)Affixes.sub_EHR, 7.3}
        }));
            QingqueContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Body_5star, 15, (uint)Affixes.main_BodyCR, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 118},
            {(uint)Affixes.sub_HPPercent, 10.3},
            {(uint)Affixes.sub_ATKPercent, 3.4},
            {(uint)Affixes.sub_CD, 5.1}
        }));
            QingqueContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 71},
            {(uint)Affixes.sub_ATK, 38},
            {(uint)Affixes.sub_CR, 6.1},
            {(uint)Affixes.sub_CD, 16.8}
        }));
            QingqueContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 15, (uint)Affixes.main_PlanarQUA, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 11.2},
            {(uint)Affixes.sub_SPD, 3},
            {(uint)Affixes.sub_CD, 18.1},
            {(uint)Affixes.sub_BE, 6.4}
        }));
            QingqueContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_DEFPercent, 14.5},
            {(uint)Affixes.sub_SPD, 3},
            {(uint)Affixes.sub_CR, 9.3}
        }));
            //define sampo relics
            SampoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 3.2},
            {(uint)Affixes.sub_EHR, 12},
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_ATK, 21}
        }));
            SampoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_ERES, 7.7},
            {(uint)Affixes.sub_EHR, 4.3},
            {(uint)Affixes.sub_HP, 118}
        }));
            SampoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_DEFPercent, 4.8},
            {(uint)Affixes.sub_BE, 18.1},
            {(uint)Affixes.sub_HPPercent, 11.2}
        }));
            SampoContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_EHR, 8.2},
            {(uint)Affixes.sub_DEFPercent, 15.1},
            {(uint)Affixes.sub_ATKPercent, 4.3},
            {(uint)Affixes.sub_DEF, 33}
        }));
            SampoContain.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Planar_5star, 15, (uint)Affixes.main_PlanarATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_HPPercent, 6.9},
            {(uint)Affixes.sub_EHR, 8.2},
            {(uint)Affixes.sub_DEF, 35}
        }));
            SampoContain.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_ERES, 6.9},
            {(uint)Affixes.sub_EHR, 11.6},
            {(uint)Affixes.sub_DEF, 21}
        }));
            //define seele relics
            SeeleContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 6.1},
            {(uint)Affixes.sub_EHR, 4.3},
            {(uint)Affixes.sub_CD, 23.3},
            {(uint)Affixes.sub_HPPercent, 7.3}
        }));
            SeeleContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 11},
            {(uint)Affixes.sub_DEFPercent, 4.8},
            {(uint)Affixes.sub_CD, 12.9},
            {(uint)Affixes.sub_DEF, 40}
        }));
            SeeleContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Body_5star, 15, (uint)Affixes.main_BodyCR, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 29.1},
            {(uint)Affixes.sub_ERES, 4.3},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_HP, 84}
        }));
            SeeleContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 6.1},
            {(uint)Affixes.sub_HPPercent, 4.3},
            {(uint)Affixes.sub_CD, 19.4},
            {(uint)Affixes.sub_HP, 76}
        }));
            SeeleContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 15, (uint)Affixes.main_PlanarQUA, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 5.8},
            {(uint)Affixes.sub_EHR, 3.8},
            {(uint)Affixes.sub_CD, 16.8},
            {(uint)Affixes.sub_ATKPercent, 8.2}
        }));
            SeeleContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 5.8},
            {(uint)Affixes.sub_BE, 12.9},
            {(uint)Affixes.sub_CD, 19.4},
            {(uint)Affixes.sub_EHR, 4.3}
        }));
            //define serval relics
            ServalContain.putRelic(RelicFactory.craftRelic((uint)Relics.Band_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 19},
            {(uint)Affixes.sub_DEFPercent, 10.7},
            {(uint)Affixes.sub_CR, 8.4},
            {(uint)Affixes.sub_CD, 11.6}
        }));
            ServalContain.putRelic(RelicFactory.craftRelic((uint)Relics.Band_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 7.3},
            {(uint)Affixes.sub_ATKPercent, 7.3},
            {(uint)Affixes.sub_CR, 8.7},
            {(uint)Affixes.sub_CD, 11}
        }));
            ServalContain.putRelic(RelicFactory.craftRelic((uint)Relics.Band_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 10.3},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_CR, 6.1},
            {(uint)Affixes.sub_ERES, 3.8}
        }));
            ServalContain.putRelic(RelicFactory.craftRelic((uint)Relics.Band_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_ATKPercent, 8.2},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 11.6}
        }));
            ServalContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 15, (uint)Affixes.main_PlanarELEC, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 38},
            {(uint)Affixes.sub_HPPercent, 7.3},
            {(uint)Affixes.sub_ATKPercent, 11.2},
            {(uint)Affixes.sub_CD, 11.6}
        }));
            ServalContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 6.1},
            {(uint)Affixes.sub_CD, 17.4},
            {(uint)Affixes.sub_ERES, 3.8},
            {(uint)Affixes.sub_BE, 12.3}
        }));
            //define silver wolf relics
            SilverWolfContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4.3},
            {(uint)Affixes.sub_CR, 3.2},
            {(uint)Affixes.sub_CD, 17.4},
            {(uint)Affixes.sub_EHR, 15.5}
        }));
            SilverWolfContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 3.4},
            {(uint)Affixes.sub_ATKPercent, 8.6},
            {(uint)Affixes.sub_SPD, 9},
            {(uint)Affixes.sub_CR, 5.8}
        }));
            SilverWolfContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Body_5star, 15, (uint)Affixes.main_BodyCR, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 84},
            {(uint)Affixes.sub_ATKPercent, 4.3},
            {(uint)Affixes.sub_SPD, 6},
            {(uint)Affixes.sub_EHR, 7.7}
        }));
            SilverWolfContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_CR, 2.9},
            {(uint)Affixes.sub_CD, 12.9},
            {(uint)Affixes.sub_EHR, 15.1}
        }));
            SilverWolfContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Planar_5star, 15, (uint)Affixes.main_PlanarQUA, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 7.7},
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_CD, 11.6},
            {(uint)Affixes.sub_EHR, 4.3}
        }));
            SilverWolfContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CR, 2.5},
            {(uint)Affixes.sub_CD, 17.4},
            {(uint)Affixes.sub_EHR, 10.3}
        }));
            //define sushang relics
            SushangContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 6.1},
            {(uint)Affixes.sub_CD, 16.8},
            {(uint)Affixes.sub_ERES, 8.6},
            {(uint)Affixes.sub_BE, 11}
        }));
            SushangContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 8.6},
            {(uint)Affixes.sub_SPD, 3},
            {(uint)Affixes.sub_CR, 5.8},
            {(uint)Affixes.sub_BE, 17.4}
        }));
            SushangContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Body_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 33},
            {(uint)Affixes.sub_ATKPercent, 8.6},
            {(uint)Affixes.sub_DEFPercent, 14.5},
            {(uint)Affixes.sub_CD, 11}
        }));
            SushangContain.putRelic(RelicFactory.craftRelic((uint)Relics.Thief_Shoe_5star, 15, (uint)Affixes.main_BodyCR, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 16},
            {(uint)Affixes.sub_DEF, 16},
            {(uint)Affixes.sub_CR, 6.1},
            {(uint)Affixes.sub_BE, 23.9}
        }));
            SushangContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 15, (uint)Affixes.main_PlanarPHYS, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 7.3},
            {(uint)Affixes.sub_ATKPercent, 10.8},
            {(uint)Affixes.sub_CR, 2.9},
            {(uint)Affixes.sub_CD, 12.9}
        }));
            SushangContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Rope_5star, 15, (uint)Affixes.main_RopeBE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 35},
            {(uint)Affixes.sub_ATKPercent, 6.9},
            {(uint)Affixes.sub_DEFPercent, 4.8},
            {(uint)Affixes.sub_CR, 9.3}
        }));
            //define tingyun relics
            TingyunContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 7},
            {(uint)Affixes.sub_EHR, 3.8},
            {(uint)Affixes.sub_BE,11.6 },
            {(uint)Affixes.sub_DEF, 35}
        }));
            TingyunContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_DEF, 40},
            {(uint)Affixes.sub_HPPercent, 3.4},
            {(uint)Affixes.sub_HP, 80}
        }));
            TingyunContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_DEFPercent, 9.1},
            {(uint)Affixes.sub_ERES, 7.3},
            {(uint)Affixes.sub_DEF, 38}
        }));
            TingyunContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_EHR, 3.4},
            {(uint)Affixes.sub_HPPercent, 15.5},
            {(uint)Affixes.sub_ERES, 8.6},
            {(uint)Affixes.sub_HP, 38}
        }));
            TingyunContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Planar_5star, 15, (uint)Affixes.main_PlanarATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 8},
            {(uint)Affixes.sub_ERES, 7.7},
            {(uint)Affixes.sub_EHR, 10.8},
            {(uint)Affixes.sub_HPPercent, 4.3}
        }));
            TingyunContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 5.1},
            {(uint)Affixes.sub_DEFPercent, 4.8},
            {(uint)Affixes.sub_ATKPercent, 15.5},
            {(uint)Affixes.sub_HP, 71}
        }));
            //define topaz relics
            TopazContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 19},
            {(uint)Affixes.sub_ATKPercent, 7.3},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_CR, 13.9}
        }));
            TopazContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 7.7},
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_CD, 6.4},
            {(uint)Affixes.sub_EHR, 7.7}
        }));
            TopazContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_HPPercent, 7.3},
            {(uint)Affixes.sub_ATKPercent, 15.1},
            {(uint)Affixes.sub_CR, 3.2}
        }));
            TopazContain.putRelic(RelicFactory.craftRelic((uint)Relics.Grand_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 4.3},
            {(uint)Affixes.sub_ATKPercent, 8.2},
            {(uint)Affixes.sub_CR, 12.3},
            {(uint)Affixes.sub_BE, 5.1}
        }));
            TopazContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 19},
            {(uint)Affixes.sub_HPPercent, 7.3},
            {(uint)Affixes.sub_CR, 8.7},
            {(uint)Affixes.sub_CD, 11}
        }));
            TopazContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 110},
            {(uint)Affixes.sub_ATK, 40},
            {(uint)Affixes.sub_CR, 5.8},
            {(uint)Affixes.sub_CD, 6.4}
        }));
            //define welt relics
            WeltContain.putRelic(RelicFactory.craftRelic((uint)Relics.Wastelander_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HPPercent, 3.8},
            {(uint)Affixes.sub_CR, 8.1},
            {(uint)Affixes.sub_CD, 12.9},
            {(uint)Affixes.sub_EHR, 12.9}
        }));
            WeltContain.putRelic(RelicFactory.craftRelic((uint)Relics.Wastelander_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 42},
            {(uint)Affixes.sub_ATKPercent, 7.7},
            {(uint)Affixes.sub_CR, 5.8},
            {(uint)Affixes.sub_CD, 16.8}
        }));
            WeltContain.putRelic(RelicFactory.craftRelic((uint)Relics.Wastelander_Body_5star, 15, (uint)Affixes.main_BodyCR, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 38},
            {(uint)Affixes.sub_ATK, 40},
            {(uint)Affixes.sub_ATKPercent, 10.8},
            {(uint)Affixes.sub_CD, 12.9}
        }));
            WeltContain.putRelic(RelicFactory.craftRelic((uint)Relics.Wastelander_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 35},
            {(uint)Affixes.sub_ATKPercent, 3.4},
            {(uint)Affixes.sub_CD, 11},
            {(uint)Affixes.sub_EHR, 10.8}
        }));
            WeltContain.putRelic(RelicFactory.craftRelic((uint)Planar.Herta_Planar_5star, 15, (uint)Affixes.main_PlanarIMG, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 114},
            {(uint)Affixes.sub_ATKPercent, 3.4},
            {(uint)Affixes.sub_SPD, 4},
            {(uint)Affixes.sub_CR, 5.1}
        }));
            WeltContain.putRelic(RelicFactory.craftRelic((uint)Planar.Herta_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_SPD, 3},
            {(uint)Affixes.sub_CD, 18.7},
            {(uint)Affixes.sub_EHR, 12.9},
            {(uint)Affixes.sub_ERES, 3.8}
        }));
            //define xueyi relics
            XueyiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 15.2},
            {(uint)Affixes.sub_DEFPercent, 5.4},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_HPPercent, 8.6}
        }));
            XueyiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 5.8},
            {(uint)Affixes.sub_ATKPercent, 3.8},
            {(uint)Affixes.sub_CD, 24.6},
            {(uint)Affixes.sub_HP, 71}
        }));
            XueyiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 8},
            {(uint)Affixes.sub_HPPercent, 8.2},
            {(uint)Affixes.sub_BE, 11},
            {(uint)Affixes.sub_HP, 33}
        }));
            XueyiContain.putRelic(RelicFactory.craftRelic((uint)Relics.Genius_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 2.5},
            {(uint)Affixes.sub_ATKPercent, 8.2},
            {(uint)Affixes.sub_CD, 16.1},
            {(uint)Affixes.sub_ATK, 38}
        }));
            XueyiContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 11.9},
            {(uint)Affixes.sub_ERES, 7.7},
            {(uint)Affixes.sub_SPD, 5},
            {(uint)Affixes.sub_HP, 42}
        }));
            XueyiContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeBE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_ATKPercent, 7.7},
            {(uint)Affixes.sub_CD, 6.4},
            {(uint)Affixes.sub_HPPercent, 7.7}
        }));
            //define yanqing relics
            YanqingContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 6.4},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_CD, 18.7},
            {(uint)Affixes.sub_ATKPercent, 7.7}
        }));
            YanqingContain.putRelic(RelicFactory.craftRelic((uint)Relics.Musketeer_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 16.8},
            {(uint)Affixes.sub_HPPercent, 3.4},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_DEF, 55}
        }));
            YanqingContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_BE, 5.8},
            {(uint)Affixes.sub_DEFPercent, 5.4},
            {(uint)Affixes.sub_ERES, 15.9},
            {(uint)Affixes.sub_HP, 84}
        }));
            YanqingContain.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 18.7},
            {(uint)Affixes.sub_ATK, 57},
            {(uint)Affixes.sub_EHR, 3.4},
            {(uint)Affixes.sub_HP, 42}
        }));
            YanqingContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarICE, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CD, 12.9},
            {(uint)Affixes.sub_ATKPercent, 7.7},
            {(uint)Affixes.sub_ERES, 10.8},
            {(uint)Affixes.sub_DEF, 19}
        }));
            YanqingContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 9},
            {(uint)Affixes.sub_SPD, 2},
            {(uint)Affixes.sub_CD, 11.6},
            {(uint)Affixes.sub_HP, 71}
        }));
            //define yukong relics
            YukongContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Head_5star, 15, (uint)Affixes.main_HeadHP, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_DEF, 21},
            {(uint)Affixes.sub_SPD, 6},
            {(uint)Affixes.sub_CR, 5.8},
            {(uint)Affixes.sub_CD, 17.4}
        }));
            YukongContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATKPercent, 10.3},
            {(uint)Affixes.sub_DEFPercent, 4.8},
            {(uint)Affixes.sub_CR, 8.4},
            {(uint)Affixes.sub_CD, 12.3}
        }));
            YukongContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_HP, 84},
            {(uint)Affixes.sub_DEFPercent, 7.7},
            {(uint)Affixes.sub_CR, 8.7},
            {(uint)Affixes.sub_ERES, 7.3}
        }));
            YukongContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 19},
            {(uint)Affixes.sub_CR, 11.6},
            {(uint)Affixes.sub_EHR, 3.4},
            {(uint)Affixes.sub_ERES, 8.6}
        }));
            YukongContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Planar_5star, 15, (uint)Affixes.main_PlanarIMG, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_ATK, 38},
            {(uint)Affixes.sub_DEFPercent, 14.5},
            {(uint)Affixes.sub_CR, 2.5},
            {(uint)Affixes.sub_CD, 18.1}
        }));
            YukongContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, double>
        {
            {(uint)Affixes.sub_CR, 11.9},
            {(uint)Affixes.sub_CD, 5.1},
            {(uint)Affixes.sub_ERES, 8.2},
            {(uint)Affixes.sub_BE, 5.1}
        }));

        }
        public List<BattleRelic> getCharacterRelics(uint avatarId)
        {
            AvatarRelicContainer temp;
            return avatarContainers.TryGetValue(avatarId, out temp) ? temp.getRelicsAsList() : defaultContain.getRelicsAsList();
        }
        public BattleEquipment GetCharacterEquipment(uint avatarId)
        {
            AvatarRelicContainer temp;
            return avatarContainers.TryGetValue(avatarId, out temp) ? temp.getEquipment() : defaultContain.getEquipment();
        }
    }
}