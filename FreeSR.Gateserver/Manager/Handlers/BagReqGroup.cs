using DotNetty.Transport.Channels;
using FreeSR.Gateserver.Manager.Constants;
using FreeSR.Gateserver.Manager.Enums;
using FreeSR.Gateserver.Manager.Handlers.Core;
using FreeSR.Gateserver.Network;
using FreeSR.Proto;
using NLog;
using static FreeSR.Gateserver.Manager.Enums.AvatarEnum;

namespace FreeSR.Gateserver.Manager.Handlers
{
    internal class BagReqGroup
    {
        private static readonly Logger s_log = LogManager.GetCurrentClassLogger();
        [Handler(CmdType.CmdGetBagCsReq)]
        public static void OnGetBagCsReq(NetSession session, int cmdId, object data)
        {
            var response = new GetBagScRsp
            {
                Retcode = 0,
                MaterialList = {
                    new Material { Num = 1, Tid = 236},
                },
            };
            session.Send(CmdType.CmdGetBagScRsp, response);
        }
        
    }
}
