namespace FreeSR.Dispatch.Handlers
{
    using Ceen;
    using FreeSR.Dispatch.Util;
    using FreeSR.Proto;
    using System.Threading.Tasks;

    internal class QueryGatewayHandler : IHttpModule
    {
        public async Task<bool> HandleAsync(IHttpContext context)
        {
            context.Response.StatusCode = HttpStatusCode.OK;
            context.Response.ContentType = "text/plain";
            await context.Response.WriteAllAsync(Convert.ToBase64String(ProtobufUtil.Serialize(new Gateserver
            {
                Retcode = 0,
                Msg0 = "OK",
                Ip = "127.0.0.1",
                RegionName = "localhost",
                Port = 22301,
                B1 = true,
                B2 = true,
                B3 = true,
                B4 = true,
                B5 = true,
                B6 = true,
                B7 = true,
                B8 = true,
                useTcp = true,
                //MdkResVersion = "5335706",
                AssetBundleUrl = "https://autopatchcn.bhsr.com/asb/BetaLive/output_6510636_cb4da670a18a",
                LuaUrl = "https://autopatchcn.bhsr.com/lua/BetaLive/output_6516960_dede96733b5b",
                ExResourceUrl = "https://autopatchcn.bhsr.com/design_data/BetaLive/output_6519585_2be8ac313835",
                IfixVersion ="https://autopatchcn.bhsr.com/ifix/BetaLive/output_6512621_6790fbcff1bd",
            })));

            return true;
        }
    }
}
