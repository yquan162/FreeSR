namespace FreeSR.Gateserver.Manager.Handlers
{
    using FreeSR.Gateserver.Manager.Constants;
    using FreeSR.Gateserver.Manager.Handlers.Core;
    using FreeSR.Gateserver.Network;
    using FreeSR.Proto;
    using static FreeSR.Gateserver.Manager.Enums.AvatarEnum;

    internal static class AvatarReqGroup
    {
        [Handler(CmdType.CmdGetAvatarDataCsReq)]
        public static void OnGetAvatarDataCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as GetAvatarDataCsReq;

            var response = new GetAvatarDataScRsp
            {
                Retcode = 0,
                IsAll = request.IsGetAll
            };

            uint[] characters = Enum.GetValues(typeof(Avatars)).Cast<uint>().ToArray();

            foreach (uint id in characters)
            {
                var avatarData = new Avatar
                {
                    BaseAvatarId = id,
                    Exp = 0,
                    Level = 80,
                    Promotion = 6,
                    Rank = AvatarRanks.getRank(id),
                    EquipmentUniqueId = 0
                };
                List<uint> SkillIdEnds = new List<uint> { 1, 2, 3, 4, 7, 101, 102, 103, 201, 202, 203, 204, 205, 206, 207, 208, 209, 210 };
                foreach (uint end in SkillIdEnds)
                {
                    uint level = 1;
                    if (end == 1) level = 6;
                    else if (end < 4 || end == 4) level = 10;
                    if (end > 4) level = 1;
                    avatarData.SkilltreeLists.Add(new AvatarSkillTree
                    {
                        PointId = id * 1000 + end,
                        Level = level
                    });
                }

                response.AvatarLists.Add(avatarData);
            }

            session.Send(CmdType.CmdGetAvatarDataScRsp, response);
        }
    }
}
