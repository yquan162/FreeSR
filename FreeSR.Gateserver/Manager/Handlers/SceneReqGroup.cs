namespace FreeSR.Gateserver.Manager.Handlers
{
    using FreeSR.Gateserver.Manager.Handlers.Core;
    using FreeSR.Gateserver.Network;
    using FreeSR.Proto;
    using Newtonsoft.Json.Converters;
    using System.Numerics;


    internal static class SceneReqGroup
    {
        [Handler(CmdType.CmdGetCurSceneInfoCsReq)]
        public static void OnGetCurSceneInfoCsReq(NetSession session, int cmdId, object data)
        {
            SceneInfo scene = new SceneInfo
            {
                GameModeType = 1,
                //Bkmbkahohif = 1,
                //Admbbnbnibk = 1,
                EntryId = 2032101,
                PlaneId = 20321,
                FloorId = 20321001,
            };

            /*scene.EntityLists.Add(new SceneEntityInfo
            {
                EntityId = 0,
                GroupId = 0,
                InstId = 0,
                Motion = new MotionInfo()
                {
                    Pos = new Vector(),
                    Rot = new Vector()
                }
            });*/

            session.Send(CmdType.CmdGetCurSceneInfoScRsp, new GetCurSceneInfoScRsp
            {
                Scene = scene,
                Retcode = 0
            });
        }

        [Handler(CmdType.CmdGetSceneMapInfoCsReq)]
        public static void OnGetSceneMapInfoCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as GetSceneMapInfoCsReq;

            uint[] back = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 0 };

            var mapinfo = new SceneMapInfo
            {
                Retcode = 0,
                LightenSectionLists = back,
                ChestLists = {
                    new ChestInfo
                    {
                        ChestType = ChestType.MapInfoChestTypeNormal
                    },
                    new ChestInfo
                    {
                        ChestType = ChestType.MapInfoChestTypePuzzle
                    },
                    new ChestInfo
                    {
                        ChestType = ChestType.MapInfoChestTypeChallenge
                    }
                },
            };

            var response = new GetSceneMapInfoScRsp
            {
                Retcode = 0,
                EntryId = request.EntryIdLists[0],
                CurMapEntryId = request.EntryId,
                SceneMapInfoes = { mapinfo },
                LightenSectionLists = back,
            };

            session.Send(CmdType.CmdGetSceneMapInfoScRsp, response);
        }
        /*
        [Handler(CmdType.CmdSceneEntityMoveCsReq)]
        public static void OnSceneEntityMoveCsReq(NetSession session, int cmdId, object data)
        {
            var Timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
            var response = new SceneEntityMoveScRsp { Retcode = 0,
                DownloadData = new ClientDownloadData
                {
                    Version = 51,
                    Time = Timestamp,
                    Data = Convert.FromBase64String("G0x1YVMBGZMNChoKBAQICHhWAAAAAAAAAAAAAAAod0ABD0BGcmVlU1JMdWEudHh0AAAAAAAAAAAAAQccAAAAJABAAClAQAApgEAAKcBAAFYAAQAsgAABXUBBAOSAQQAkAUAAKcFBAikBQgIpQUIC7AAAAWyAAACWgAIA6cDCAMEAwwEWAQMAqoABgKlBgQCpQUMDqYFDAxLAQwMRQACAqUGBAJ9BRIiewP1/GQCAABIAAAAEA0NTBAxVbml0eUVuZ2luZQQLR2FtZU9iamVjdAQFRmluZAQpVUlSb290L0Fib3ZlRGlhbG9nL0JldGFIaW50RGlhbG9nKENsb25lKQQYR2V0Q29tcG9uZW50c0luQ2hpbGRyZW4EB3R5cGVvZgQEUlBHBAdDbGllbnQEDkxvY2FsaXplZFRleHQTAAAAAAAAAAAEB0xlbmd0aBMBAAAAAAAAAAQLZ2FtZU9iamVjdAQFbmFtZQQJSGludFRleHQEBXRleHQUYTxiPk5haCBJJ2QgV2luPC9iPgEAAAABAAAAAAAcAAAAAQAAAAEAAAABAAAAAQAAAAEAAAABAAAAAwAAAAMAAAADAAAAAwAAAAMAAAADAAAAAwAAAAMAAAAEAAAABAAAAAQAAAAEAAAABAAAAAUAAAAFAAAABQAAAAUAAAAFAAAABgAAAAYAAAAEAAAACQAAAAYAAAAEb2JqBgAAABwAAAAHY29tcHRzDgAAABwAAAAMKGZvciBpbmRleCkSAAAAGwAAAAwoZm9yIGxpbWl0KRIAAAAbAAAACyhmb3Igc3RlcCkSAAAAGwAAAAJpEwAAABoAAAABAAAABV9FTlY=")
                }
            
            };
            session.Send(CmdType.CmdSceneEntityMoveScRsp, response);
        }*/
    }
}
