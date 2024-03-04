namespace FreeSR.Gateserver.Manager.Handlers
{
    using FreeSR.Gateserver.Manager.Enums;
    using MongoDB.Bson;
    using MongoDB.Driver;
    using FreeSR.Gateserver.Manager.Handlers.Core;
    using FreeSR.Gateserver.Network;
    using static FreeSR.Gateserver.Manager.Enums.AvatarEnum;
    using FreeSR.Proto;
    using NLog;

    internal static class LineupReqGroup
    {
        private static readonly Logger s_log = LogManager.GetCurrentClassLogger();
        public static MongoClient client = new MongoClient("mongodb://localhost:27017");
        public static IMongoDatabase db = client.GetDatabase("FreeSR");
        public static IMongoCollection<BsonDocument> collection = db.GetCollection<BsonDocument>("lineup");
        public static uint Avatar1 = (uint)Avatars.Acheron;
        public static uint Avatar2 = (uint)Avatars.Aventurine;
        public static uint Avatar3 = (uint)Avatars.Gallagher;
        public static uint Avatar4 = 0;
        [Handler(CmdType.CmdGetCurLineupDataCsReq)]
        public static void OnGetCurLineupDataCsReq(NetSession session, int cmdId, object data)
        {
            checkDBExisting();
            var response = new GetCurLineupDataScRsp
            {
                Retcode = 0
            };

            response.Lineup = new LineupInfo
            {
                ExtraLineupType = ExtraLineupType.LineupNone,
                Name = "Squad 1",
                LeaderSlot = 0,
                Mp = 5,
                MaxMp = 5
            };

            var characters = getAvatarsIdsFromDB();

            foreach (uint id in characters)
            {
                if (id != 0)
                {
                    response.Lineup.AvatarLists.Add(new LineupAvatar
                    {
                        AvatarType = AvatarType.AvatarFormalType,
                        Hp = 10000,
                        Sp = new AmountInfo { CurAmount = 1000, MaxAmount = 1000 },
                        Satiety = 100,
                        Id = id,
                        Slot = (uint)response.Lineup.AvatarLists.Count
                    });
                }
            }

            session.Send(CmdType.CmdGetCurLineupDataScRsp, response);
        }

        [Handler(CmdType.CmdGetAllLineupDataCsReq)]
        public static void OnGetAllLineupDataCsReq(NetSession session, int cmdId, object data)
        {
            checkDBExisting();
            var response = new GetAllLineupDataScRsp
            {
                Retcode = 0,
                CurIndex = 0,
            };

            response.LineupLists.Add(new LineupInfo
            {
                ExtraLineupType = ExtraLineupType.LineupNone,
                Name = "Squad 1",
                Mp = 5,
                MaxMp = 5,
                LeaderSlot = 0
            });

            var characters = getAvatarsIdsFromDB();

            foreach (uint id in characters)
            {
                if (id != 0)
                {
                    response.LineupLists[0].AvatarLists.Add(new LineupAvatar
                    {
                        AvatarType = AvatarType.AvatarFormalType,
                        Sp = new AmountInfo { CurAmount = 1000, MaxAmount = 1000 },
                        Hp = 10000,
                        Satiety = 100,
                        Id = id,
                        Slot = (uint)response.LineupLists[0].AvatarLists.Count
                    });
                }
            }

            session.Send(CmdType.CmdGetAllLineupDataScRsp, response);
        }

        [Handler(CmdType.CmdChangeLineupLeaderCsReq)]
        public static void OnChangeLineupLeaderCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as ChangeLineupLeaderCsReq;
            session.Send(CmdType.CmdChangeLineupLeaderScRsp, new ChangeLineupLeaderScRsp
            {
                Slot = request.Slot,
                Retcode = 0
            });
        }

        [Handler(CmdType.CmdJoinLineupCsReq)]
        public static void OnJoinLineupCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as JoinLineupCsReq;
            if (request.Slot == 0) Avatar1 = request.BaseAvatarId;
            if (request.Slot == 1) Avatar2 = request.BaseAvatarId;
            if (request.Slot == 2) Avatar3 = request.BaseAvatarId;
            if (request.Slot == 3) Avatar4 = request.BaseAvatarId;
            RefreshLineup(session);

            session.Send(CmdType.CmdJoinLineupScRsp, new JoinLineupScRsp
            {
                Retcode = 0
            });
        }

        [Handler(CmdType.CmdReplaceLineupCsReq)]
        public static void OnReplaceLineupCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as ReplaceLineupCsReq;
            Avatar1 = 0; Avatar2 = 0; Avatar3 = 0; Avatar4 = 0;
            foreach (LineupSlotData slotData in request.LineupSlotLists)
            {
                if (slotData.Slot == 0) Avatar1 = slotData.Id;
                if (slotData.Slot == 1) Avatar2 = slotData.Id;
                if (slotData.Slot == 2) Avatar3 = slotData.Id;
                if (slotData.Slot == 3) Avatar4 = slotData.Id;
            }

            RefreshLineup(session);
            session.Send(CmdType.CmdReplaceLineupScRsp, new ReplaceLineupScRsp
            {
                Retcode = 0
            });
        }

        [Handler(CmdType.CmdQuitLineupCsReq)]
        public static void OnQuitLineupCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as QuitLineupCsReq;
            if (request.BaseAvatarId == Avatar1) Avatar1 = 0;
            if (request.BaseAvatarId == Avatar2) Avatar2 = 0;
            if (request.BaseAvatarId == Avatar3) Avatar3 = 0;
            if (request.BaseAvatarId == Avatar4) Avatar4 = 0;

            RefreshLineup(session);
            session.Send(CmdType.CmdQuitLineupScRsp, new QuitLineupScRsp
            {
                Retcode = 0,
                BaseAvatarId = request.BaseAvatarId,
                IsVirtual = request.IsVirtual
            });
        }
        public static void RefreshLineup(NetSession session) {
            var characters = new uint[] { Avatar1, Avatar2, Avatar3, Avatar4 };
            checkDBExisting();
            var existingLineup = collection.Find(new BsonDocument()).FirstOrDefault();
            existingLineup["Avatar1"] = characters[0];
            existingLineup["Avatar2"] = characters[1];
            existingLineup["Avatar3"] = characters[2];
            existingLineup["Avatar4"] = characters[3];
            var filter = new BsonDocument();
            var replaceResult = collection.ReplaceOne(filter, existingLineup);

            if (replaceResult.ModifiedCount > 0)
            {
                s_log.Info("Document updated successfully.");
            }
            else
            {
                s_log.Warn("Failed to update document.");
            }
            var response = new SyncLineupNotify
            {
                Lineup = new LineupInfo
                {
                    ExtraLineupType = ExtraLineupType.LineupNone,
                    Name = "Squad 1",
                    Mp = 5,
                    MaxMp = 5,
                    LeaderSlot = 0
                }
            };
            foreach (uint id in characters)
            {
                if (id != 0)
                {
                    response.Lineup.AvatarLists.Add(new LineupAvatar
                    {
                        AvatarType = AvatarType.AvatarFormalType,
                        Sp = new AmountInfo { CurAmount = 1000, MaxAmount = 1000 },
                        Hp = 10000,
                        Satiety = 100,
                        Id = id,
                        Slot = (uint)response.Lineup.AvatarLists.Count
                    });
                }
            }
            session.Send(CmdType.CmdSyncLineupNotify, response);
        }
        public static void checkDBExisting()
        {
            if (!db.ListCollectionNames().ToList().Contains("lineup"))
            {
                db.CreateCollection("lineup");
                s_log.Info("Creating lineup collection because collection doesn't exist.");
            }
            long count = collection.EstimatedDocumentCount();
            if (count == 0)
            {
                var document = new BsonDocument
                    {
                        {"Avatar1", Avatar1},
                        {"Avatar2", Avatar2},
                        {"Avatar3", Avatar3},
                        {"Avatar4", Avatar4}
                    };
                collection.InsertOne(document);
                s_log.Info("Default avatarIds inserted into db.");
            }
        }
        public static List<uint> getAvatarsIdsFromDB()
        {
            var list = new List<uint>();
            var existingLineup = collection.Find(new BsonDocument()).FirstOrDefault();
            list.Add((uint)existingLineup["Avatar1"]);
            list.Add((uint)existingLineup["Avatar2"]);
            list.Add((uint)existingLineup["Avatar3"]);
            list.Add((uint)existingLineup["Avatar4"]);
            s_log.Info($"updated lineup: {String.Join(", ", list.ToArray())}");
            return list;
        }
    }
}
