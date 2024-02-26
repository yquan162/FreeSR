using FreeSR.Gateserver.Manager.Handlers.Core;
using static FreeSR.Gateserver.Manager.Handlers.LineupReqGroup;
using FreeSR.Gateserver.Network;
using FreeSR.Proto;
using static FreeSR.Gateserver.Manager.Enums.AffixEnum;
using static FreeSR.Gateserver.Manager.Enums.AvatarEnum;
using static FreeSR.Gateserver.Manager.Enums.LightConeEnum;
using FreeSR.Gateserver.Manager.Enums;
using FreeSR.Gateserver.Manager.Factory;
using NLog;
namespace FreeSR.Gateserver.Manager.Handlers
{
    internal static class BattleReqGroup
    {
        private static readonly Logger s_log = LogManager.GetCurrentClassLogger();
        [Handler(CmdType.CmdSetLineupNameCsReq)]
        public static void OnSetLineupNameCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as SetLineupNameCsReq;
            uint GlobalSceneId = 0;
            bool isNum = uint.TryParse(request.Name, out GlobalSceneId);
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
            if (request.Name == "battle")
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
            else if(request.Name == "return")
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
                        Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 1,
                    EntryId = 2032101,
                    PlaneId = 20321,
                    FloorId = 20321001,
                };

                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = 2032101,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                    }
                });

            }
            else if (request.Name == "golden")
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
                        Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 1,
                    EntryId = 1030101,
                    PlaneId = 10301,
                    FloorId = 10301001,
                };

                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = 1030101,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                    }
                });

            }
            else if (request.Name == "reverie")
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
                        Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 1,
                    EntryId = 1030501,
                    PlaneId = 10305,
                    FloorId = 10305001,
                };

                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = 1030501,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                    }
                });

            }
            else if (request.Name == "dreamsedge")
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
                        Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 1,
                    EntryId = 2031301,
                    PlaneId = 20313,
                    FloorId = 20313001,
                };

                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = 2031301,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                    }
                });

            }
            else if (request.Name == "childsdream")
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
                        Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 1,
                    EntryId = 2031201,
                    PlaneId = 20312,
                    FloorId = 20312001,
                };
                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = 2031201,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                    }
                });

            }
            else if (request.Name == "reveriedream")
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
                        Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 1,
                    EntryId = 2031101,
                    PlaneId = 20311,
                    FloorId = 20311001,
                };

                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = 2031101,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                    }
                });

            }
            else if (request.Name == "horizon")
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
                        Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 1,
                    EntryId = 2032301,
                    PlaneId = 20323,
                    FloorId = 20323001,
                };

                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = 2032301,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                    }
                });

            }
            else if (request.Name == "dewlight")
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
                        Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
                        AvatarType = AvatarType.AvatarFormalType,
                        Slot = (uint)lineupInfo.AvatarLists.Count
                    });
                }

                var sceneInfo = new SceneInfo
                {
                    GameModeType = 1,
                    EntryId = 2032201,
                    PlaneId = 20322,
                    FloorId = 20322001,
                };

                session.Send(CmdType.CmdEnterSceneByServerScNotify, new EnterSceneByServerScNotify
                {
                    Scene = sceneInfo,
                    Lineup = lineupInfo
                });

                session.Send(CmdType.CmdSceneEntityMoveScNotify, new SceneEntityMoveScNotify
                {
                    EntryId = 2032201,
                    EntityId = 0,
                    Motion = new MotionInfo
                    {
                    }
                });

            }
            else
            {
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
                            Sp = new AmountInfo { CurAmount = 3000, MaxAmount = 3000 },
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
            AcheronContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.AlongthePassingShore, 80, 1));
            BSContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.ReforgedRemembrance, 80, 1));
            SprkContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.EarthlyEscapade, 80, 1));
            FuContain.setEquipment(EquipmentFactory.craftEquipment((uint)LightCones.SheAlreadyShutHerEyes, 80, 1));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Relics.Pioneer_Head_5star, 15, (uint)Affixes.main_BodyHPP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_ATK, 59},
                {(uint)Affixes.sub_DEF, 16},
                {(uint)Affixes.sub_CD, 7},
                {(uint)Affixes.sub_CR, 12}
            }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Relics.Pioneer_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_DEFPercent, 10},
                {(uint)Affixes.sub_SPD, 6},
                {(uint)Affixes.sub_CR, 6},
                {(uint)Affixes.sub_CD, 11}
            }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Relics.Pioneer_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HP, 33},
                {(uint)Affixes.sub_HPPercent, 8},
                {(uint)Affixes.sub_CR, 15},
                {(uint)Affixes.sub_BE, 7}
            }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Relics.Pioneer_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_DEF, 16},
                {(uint)Affixes.sub_HPPercent, 9},
                {(uint)Affixes.sub_CR, 12},
                {(uint)Affixes.sub_BE, 6}
            }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Planar_5star, 15, (uint)Affixes.main_PlanarELEC, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_DEF, 61},
                {(uint)Affixes.sub_SPD, 2},
                {(uint)Affixes.sub_CR, 7},
                {(uint)Affixes.sub_CD, 19}
            }));
            AcheronContain.putRelic(RelicFactory.craftRelic((uint)Planar.Salsotto_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_ATK, 16},
                {(uint)Affixes.sub_SPD, 3},
                {(uint)Affixes.sub_CR, 15},
                {(uint)Affixes.sub_CD, 12}
            }));
            BSContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Head_5star, 15, (uint)Affixes.main_BodyHPP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_SPD, 10},
                {(uint)Affixes.sub_CR, 3},
                {(uint)Affixes.sub_EHR, 9},
                {(uint)Affixes.sub_ERES, 9}
            }));
            BSContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_SPD, 2},
                {(uint)Affixes.sub_EHR, 16},
                {(uint)Affixes.sub_ERES, 7},
                {(uint)Affixes.sub_BE, 6}
            }));
            BSContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Body_5star, 15, (uint)Affixes.main_BodyATKP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HP, 80},
                {(uint)Affixes.sub_DEFPercent, 6},
                {(uint)Affixes.sub_SPD, 8},
                {(uint)Affixes.sub_EHR, 8}
            }));
            BSContain.putRelic(RelicFactory.craftRelic((uint)Relics.Prisoner_Shoe_5star, 15, (uint)Affixes.main_ShoesATKP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HPPercent, 8},
                {(uint)Affixes.sub_DEFPercent, 10},
                {(uint)Affixes.sub_SPD, 3},
                {(uint)Affixes.sub_EHR, 16}
            }));
            BSContain.putRelic(RelicFactory.craftRelic((uint)Planar.IPC_Planar_5star, 15, (uint)Affixes.main_PlanarWIND, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HP, 42},
                {(uint)Affixes.sub_ATKPercent, 8},
                {(uint)Affixes.sub_SPD, 13},
                {(uint)Affixes.sub_ERES, 4}
            }));
            BSContain.putRelic(RelicFactory.craftRelic((uint)Planar.IPC_Rope_5star, 15, (uint)Affixes.main_RopeATKP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HPPercent, 5},
                {(uint)Affixes.sub_EHR, 13},
                {(uint)Affixes.sub_ERES, 5},
                {(uint)Affixes.sub_BE, 17}
            }));
            SprkContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Head_5star, 15, (uint)Affixes.main_BodyHPP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_ATKPercent, 13},
                {(uint)Affixes.sub_DEFPercent, 5},
                {(uint)Affixes.sub_SPD, 4},
                {(uint)Affixes.sub_CD, 18}
            }));
            SprkContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_ATKPercent, 4},
                {(uint)Affixes.sub_SPD, 10},
                {(uint)Affixes.sub_CR, 4},
                {(uint)Affixes.sub_CD, 17}
            }));
            SprkContain.putRelic(RelicFactory.craftRelic((uint)Relics.Messenger_Body_5star, 15, (uint)Affixes.main_BodyCD, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HP, 33},
                {(uint)Affixes.sub_ATK, 69},
                {(uint)Affixes.sub_HPPercent, 5},
                {(uint)Affixes.sub_SPD, 4}
            }));
            SprkContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Shoe_5star, 15, (uint)Affixes.main_ShoesSPD, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HPPercent, 12},
                {(uint)Affixes.sub_ATKPercent, 5},
                {(uint)Affixes.sub_CR, 3},
                {(uint)Affixes.sub_CD, 18}
            }));
            SprkContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Planar_5star, 15, (uint)Affixes.main_PlanarDEFP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_DEF, 21},
                {(uint)Affixes.sub_HPPercent, 8},
                {(uint)Affixes.sub_CD, 6},
                {(uint)Affixes.sub_ERES, 15}
            }));
            SprkContain.putRelic(RelicFactory.craftRelic((uint)Planar.Insumousu_Rope_5star, 15, (uint)Affixes.main_RopeEnergy, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HPPercent, 4},
                {(uint)Affixes.sub_DEFPercent, 5},
                {(uint)Affixes.sub_SPD, 11},
                {(uint)Affixes.sub_BE, 6}
            }));
            FuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Head_5star, 15, (uint)Affixes.main_BodyHPP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_ATK, 42},
                {(uint)Affixes.sub_HPPercent, 12},
                {(uint)Affixes.sub_ATKPercent, 4},
                {(uint)Affixes.sub_SPD, 4}
            }));
            FuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Guard_Hand_5star, 15, (uint)Affixes.main_HandATK, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HPPercent, 4},
                {(uint)Affixes.sub_SPD, 9},
                {(uint)Affixes.sub_CD, 6},
                {(uint)Affixes.sub_BE, 11}
            }));
            FuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Body_5star, 15, (uint)Affixes.main_BodyHPP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_ATK, 40},
                {(uint)Affixes.sub_ATKPercent, 4},
                {(uint)Affixes.sub_DEFPercent, 10},
                {(uint)Affixes.sub_SPD, 6}
            }));
            FuContain.putRelic(RelicFactory.craftRelic((uint)Relics.Disciple_Shoe_5star, 15, (uint)Affixes.main_ShoesHPP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_ATK, 35},
                {(uint)Affixes.sub_ATKPercent, 9},
                {(uint)Affixes.sub_SPD, 6},
                {(uint)Affixes.sub_HP, 38}
            }));
            FuContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Planar_5star, 15, (uint)Affixes.main_PlanarHPP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_DEFPercent, 5},
                {(uint)Affixes.sub_SPD, 5},
                {(uint)Affixes.sub_EHR, 12},
                {(uint)Affixes.sub_ERES, 8}
            }));
            FuContain.putRelic(RelicFactory.craftRelic((uint)Planar.Xianzhou_Rope_5star, 15, (uint)Affixes.main_RopeHPP, new Dictionary<uint, uint>
            {
                {(uint)Affixes.sub_HP, 38},
                {(uint)Affixes.sub_SPD, 4},
                {(uint)Affixes.sub_BE, 12},
                {(uint)Affixes.sub_ERES, 12}
            }));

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
                        equipment = EquipmentFactory.craftEquipment((uint)LightCones.AlongthePassingShore, 80, 1);
                        relics = defaultContain.getRelicsAsList();
                        break;
                }
                var avatarData = new BattleAvatar
                {
                    Id = avatarId,
                    Level = 80,
                    Promotion = 6,
                    Rank = 0,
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
