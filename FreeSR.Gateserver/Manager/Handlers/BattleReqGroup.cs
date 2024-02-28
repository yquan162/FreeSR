using FreeSR.Gateserver.Manager.Constants;
using FreeSR.Gateserver.Manager.Handlers.Core;
using FreeSR.Gateserver.Network;
using FreeSR.Proto;
using NLog;
using static FreeSR.Gateserver.Manager.Handlers.LineupReqGroup;
namespace FreeSR.Gateserver.Manager.Handlers
{
    internal static class BattleReqGroup
    {
        private static readonly Logger s_log = LogManager.GetCurrentClassLogger();
        public static uint spValue = 1000;
        [Handler(CmdType.CmdSetLineupNameCsReq)]
        public static void OnSetLineupNameCsReq(NetSession session, int cmdId, object data)
        {
            Dictionary<string, uint> penaconyScenes = new Dictionary<string, uint>() {
                {"return", 20321},
                {"golden", 10301},
                {"reverie", 10305},
                {"battle", 20101},
                {"dreamsedge", 20313},
                {"childsdream", 20312},
                {"reveriedream",20311},
                {"horizon", 20323},
                {"dewlight", 20322},
                {"dewlightout", 20322}
            };
            var request = data as SetLineupNameCsReq;
            bool isBattle = (request.Name == "battle");
            uint GlobalSceneId = 0;
            bool isNum = uint.TryParse(request.Name, out GlobalSceneId);
            if (isNum == true)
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
                        Sp = new AmountInfo { CurAmount = spValue, MaxAmount = spValue },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 1,
                    EntryId = GlobalSceneId * 100 + 1,
                    PlaneId = GlobalSceneId,
                    FloorId = GlobalSceneId * 1000 + 1,
                };

                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = GlobalSceneId * 100 + 1,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                    }
                });

            }
            else
            {
                uint localScene = penaconyScenes.ContainsKey(request.Name) ? penaconyScenes[request.Name] : default;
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
                        Sp = new AmountInfo { CurAmount = spValue, MaxAmount = spValue },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }
                var sceneInfo = new SceneInfo
                {
                    GameModeType = (isBattle) ? (uint)2 : (uint)1,
                    EntryId = localScene*100+1,
                    PlaneId = localScene,
                    FloorId = localScene*1000+1,
                };
                SceneEntityInfo calaxInfoTest = null;
                if (isBattle)
                {
                    calaxInfoTest = new SceneEntityInfo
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
                }
                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = localScene * 100 + 1,
                    EntityId = 0,
                    Motion = (isBattle) ? new MotionInfo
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
                    } : new MotionInfo
                    {
                        Pos = (request.Name == "dewlightout") ? new Vector
                        {
                            X = 150,
                            Y = -150,
                            Z = 0
                        } : null,
                        Rot = new Vector
                        {
                            Y = 0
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
                { 1, new List<uint> { 1004012 } },
                { 2, new List<uint> { 8034010 } },
                { 3, new List<uint> { 3014022 } },
                { 4, new List<uint> { 3024011 } },
                { 5, new List<uint> { 3024020 } },
            };

            Dictionary<uint, uint> monsterLevels = new Dictionary<uint, uint>
            {
                {1,83},{2,83},{3,80},{4,80},{5,80}
            };
            //basic
            var battleInfo = new SceneBattleInfo
            {
                StageId = 4121226,
                LogicRandomSeed = 639771447,
                WorldLevel = 6,
                BattleId = 3014020
            };
            //avatar
            List<uint> SkillIdEnds = new List<uint> { 1, 2, 3, 4, 7, 101, 102, 103, 201, 202, 203, 204, 205, 206, 207, 208, 209, 210 };
            List<uint> characters = new List<uint> { Avatar1, Avatar2, Avatar3, Avatar4 };
            AvatarRelics avatarRelics = new AvatarRelics();
            foreach (uint avatarId in characters)
            {
                if (avatarId != 0) {
                    s_log.Info($"create avatar {avatarId}");
                    var avatarData = new BattleAvatar
                    {
                        Id = avatarId,
                        Level = 80,
                        Promotion = 6,
                        Rank = AvatarRanks.getRank(avatarId),
                        Hp = 10000,
                        AvatarType = AvatarType.AvatarFormalType,
                        WorldLevel = 6,
                        Sp = new AmountInfo { CurAmount = spValue, MaxAmount = spValue },
                        RelicLists = avatarRelics.getCharacterRelics(avatarId),
                        EquipmentLists = { avatarRelics.GetCharacterEquipment(avatarId) }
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
            s_log.Info($"CocoonId = {request.CocoonId}, PropEntityId = {request.PropEntityId}");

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
