using FreeSR.Gateserver.Manager.Handlers.Core;
using FreeSR.Gateserver.Network;
using FreeSR.Proto;


namespace FreeSR.Gateserver.Manager.Handlers
{
    internal static class SetSignatureReqGroup
    {
        [Handler(CmdType.CmdSetSignatureCsReq)]
        public static void OnSetSignatureCsReq(NetSession session, int cmdId, object data)
        {
            var request = data as SetSignatureCsReq;
            var response = new SetSignatureScRsp
            {
                Retcode = 0,
                Signature = request.Signature,
            };
            session.Send(CmdType.CmdSetSignatureScRsp, response);
        }
    }
}
