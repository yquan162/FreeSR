using FreeSR.Gateserver.Manager.Handlers.Core;
using static FreeSR.Gateserver.Manager.Handlers.LineupReqGroup;
using FreeSR.Gateserver.Network;
using FreeSR.Proto;
using static FreeSR.Gateserver.Manager.Enums.AffixEnum;
using static FreeSR.Gateserver.Manager.Enums.AvatarEnum;
using static FreeSR.Gateserver.Manager.Enums.LightConeEnum;
using FreeSR.Gateserver.Manager.Enums;
using FreeSR.Gateserver.Manager.Factory;
namespace FreeSR.Gateserver.Manager.Handlers
{
    internal static class BattleReqGroup
    {
        [Handler(CmdType.CmdSetLineupNameCsReq)]
        public static void OnSetLineupNameCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as SetLineupNameCsReq;
            if(request.Name == "battle")
            {
                
                var lineupInfo = new LineupInfo
                {
                    ExtraLineupType = ExtraLineupType.LineupNone,
                    Name = "Squad 1",
                    Mp = 5,
                    MaxMp = 5,
                    LeaderSlot = 0
                };
                List<uint> characters = new List<uint> { Avatar1, Avatar2, Avatar3, Avatar4 };
                foreach (uint id in characters)
                {
                    if (id == 0) continue;
                    lineupInfo.AvatarLists.Add(new LineupAvatar
                    {
                        Id = id,
                        Hp = 10000,
                        Satiety = 100,
                        Sp = new AmountInfo{CurAmount = 3000,MaxAmount = 3000},
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 2,
                    EntryId = 2010101,
                    PlaneId = 20101,
                    FloorId = 20101001
                };

                var calaxInfoTest = new SceneEntityInfo
                {
                    GroupId = 19,
                    InstId = 300001,
                    EntityId = 4194583,
                    Prop = new ScenePropInfo
                    {
                        PropState = 1,
                        PropId = 808
                    },
                    Motion = new MotionInfo
                    {
                        Pos = new Vector
                        {
                            X = -570,
                            Y = 19364,
                            Z = 4480
                        },
                        Rot = new Vector
                        {
                            Y = 180000
                        }
                    },
                };

                sceneInfo.EntityLists.Add(calaxInfoTest);

                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = 2010101,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                        Pos = new Vector
                        {
                            X = -570,
                            Y = 19364,
                            Z = 4480
                        },
                        Rot = new Vector
                        {
                            Y = 180000
                        }
                    }
                });
            }

            session.Send(CmdType.CmdSetLineupNameScRsp, new SetLineupNameScRsp
            {
                Retcode = 0,
                Name = request.Name,
                Index = request.Index
            });
        }


        [Handler(CmdType.CmdStartCocoonStageCsReq)]
        public static void OnStartCocoonStageCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as StartCocoonStageCsReq;

            Dictionary<uint, List<uint>> monsterIds = new Dictionary<uint, List<uint>>
            {
                { 1, new List<uint> { 3013010, 3012010, 3013010, 3001010 } },
                { 2, new List<uint> { 8034010 } },
                { 3, new List<uint> { 3014022 } },
                { 4, new List<uint> { 3024011 } },
            };

            Dictionary<uint, uint> monsterLevels = new Dictionary<uint, uint>
            {
                {1,92},{2,93},{3,92},{4,92}
            };
            //basic
            var battleInfo = new SceneBattleInfo
            {
                StageId = 201012311,
                LogicRandomSeed = 639771447,
                WorldLevel = 6
            };
            List<AvatarRelicContainer> containers = new List<AvatarRelicContainer>();
            AvatarRelicContainer AcheronContain = new AvatarRelicContainer();
            AvatarRelicContainer BSContain = new AvatarRelicContainer();
            AvatarRelicContainer SprkContain = new AvatarRelicContainer();
            AvatarRelicContainer FuContain = new AvatarRelicContainer();
            AvatarRelicContainer defaultContain = new AvatarRelicContainer();
            containers.Add(AcheronContain);
            containers.Add(BSContain);
            containers.Add(SprkContain);
            containers.Add(FuContain);
            containers.Add(defaultContain);

            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Relics.Pioneer_Head_5star, 20, 1, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_CR, 50},
                {(uint)Affixes.sub_CD, 60},
                {(uint)Affixes.sub_SPD, 60},
                {(uint)Affixes.sub_BE, 12}
            }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Planar.Taikiyan_Planar_5star, 20, 1, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HPPercent, 47},
                {(uint)Affixes.sub_DEFPercent, 47},
                {(uint)Affixes.sub_SPD, 0},
                {(uint)Affixes.sub_BE, 1}
            }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Planar_5star, 20, 1, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_EHR, 1},
                {(uint)Affixes.sub_ATKPercent, 7},
                {(uint)Affixes.sub_SPD, 0},
                {(uint)Affixes.sub_BE, 1}
            }));
            AcheronContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.AlongthePassingShore, 80, 5));
            BSContain.putRelic(RelicFactory.craftRelic((uint)Planar.IPC_Planar_5star, 15, 1, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_EHR, 60},
                {(uint)Affixes.sub_ATKPercent, 97},
                {(uint)Affixes.sub_SPD, 50},
                {(uint)Affixes.sub_DEFPercent, 12}
            }));
            BSContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.ReforgedRemembrance, 80, 5));
            SprkContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Planar_5star, 15, 1, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_CR, 12},
                {(uint)Affixes.sub_CD, 60},
                {(uint)Affixes.sub_SPD, 80},
                {(uint)Affixes.sub_BE, 12}
            }));
            SprkContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.EarthlyEscapade, 80, 5));
            FuContain.putRelic(RelicFactory.craftRelic((uint)Planar.Herta_Planar_5star, 15, 1, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HPPercent, 47},
                {(uint)Affixes.sub_DEFPercent, 23},
                {(uint)Affixes.sub_SPD, 40},
                {(uint)Affixes.sub_ERES, 60}
            }));
            FuContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.SheAlreadyShutHerEyes, 80, 5));
            foreach(var container in containers)
            {
                container.putRelic(RelicFactory.craftRelic((uint)Relics.Hunter_Shoe_5star, 15, 1, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_EHR, 1},
                {(uint)Affixes.sub_ATKPercent, 7},
                {(uint)Affixes.sub_SPD, 0},
                {(uint)Affixes.sub_BE, 1}
            }));
                container.putRelic(RelicFactory.craftRelic((uint)Planar.Glamoth_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HPPercent, 47},
                {(uint)Affixes.sub_DEFPercent, 47},
                {(uint)Affixes.sub_SPD, 0},
                {(uint)Affixes.sub_BE, 1}
            }));
            }
            //avatar
            List<uint> SkillIdEnds = new List<uint> { 1, 2, 3, 4, 7, 101, 102, 103, 201, 202, 203, 204, 205, 206, 207, 208, 209, 210 };
            List<uint> characters = new List<uint> { Avatar1, Avatar2, Avatar3, Avatar4 };
            List<BattleRelic> relics = new List<BattleRelic>();
            foreach (uint avatarId in characters)
            {
                BattleEquipment equipment;
                switch (avatarId)
                {
                    case (uint)Avatars.Acheron:
                        equipment = AcheronContain.getEquipment();
                        relics = AcheronContain.getRelicsAsList();
                        break;
                    case (uint)Avatars.BlackSwan:
                        equipment = BSContain.getEquipment();
                        relics = BSContain.getRelicsAsList();
                        break;
                    case (uint)Avatars.Sparkle:
                        equipment = SprkContain.getEquipment();
                        relics = SprkContain.getRelicsAsList();
                        break;
                    case (uint)Avatars.FuXuan:
                        equipment = FuContain.getEquipment();
                        relics = FuContain.getRelicsAsList();
                        break;
                    default:
                        equipment = EquipmentFactory.craftEquipment((uint)LightCones.AlongthePassingShore, 80, 5);
                        relics = defaultContain.getRelicsAsList();
                        break;
                }
                var avatarData = new BattleAvatar
                {
                    Id = avatarId,
                    Level = 80,
                    Promotion = 6,
                    Rank = 6,
                    Hp = 10000,
                    AvatarType = AvatarType.AvatarFormalType,
                    WorldLevel = 6,
                    Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
                    RelicLists = relics,
                    EquipmentLists = {equipment}
                };

                foreach (uint end in SkillIdEnds)
                {
                    uint level = 1;
                    if (end == 1) level = 6;
                    else if (end < 4 || end == 4) level = 10;
                    if (end > 4) level = 1;
                    avatarData.SkilltreeLists.Add(new AvatarSkillTree
                    {
                        PointId = avatarId * 1000 + end,
                        Level = level
                    });
                }

                battleInfo.BattleAvatarLists.Add(avatarData);
            }

            //monster
            for (uint i = 1; i <= monsterIds.Count; i++)
            {
                SceneMonsterWave monsterInfo = new SceneMonsterWave
                {
                    Pkgenfbhofi = i,
                    MonsterParam = new SceneMonsterParam
                    {
                        Level = monsterLevels[i],
                    }
                };

                if (monsterIds.ContainsKey(i))
                {
                    List<uint> monsterIdList = monsterIds[i];

                    foreach (uint monsterId in monsterIdList)
                    {
                        monsterInfo.MonsterLists.Add(new SceneMonsterInfo
                        {
                            MonsterId = monsterId
                        });
                    }
                    
                }
                battleInfo.MonsterWaveLists.Add(monsterInfo);
            }

            var response = new StartCocoonStageScRsp
            {
                Retcode = 0,
                CocoonId = request.CocoonId,
                Wave = request.Wave,
                PropEntityId = request.PropEntityId,
                BattleInfo = battleInfo
            };

            session.Send(CmdType.CmdStartCocoonStageScRsp, response);
        }

        [Handler(CmdType.CmdPVEBattleResultCsReq)]
        public static void OnPVEBattleResultCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as PVEBattleResultCsReq;
            session.Send(CmdType.CmdPVEBattleResultScRsp, new PVEBattleResultScRsp
            {
                Retcode = 0,
                EndStatus = request.EndStatus
            });
        }
    }
}
