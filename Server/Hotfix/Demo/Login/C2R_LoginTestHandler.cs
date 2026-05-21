using System;


namespace ET
{
    [MessageHandler]
    public class C2R_LoginTestHandler : AMRpcHandler<C2R_LoginTest, R2C_LoginTest>
    {
        protected override async ETTask Run(Session session, C2R_LoginTest request, R2C_LoginTest response, Action reply)
        {
            response.key = "123456";

            reply();//当调用这个方法时，说明这个请求已经被处理完成了，可以返回给客户端了


            await ETTask.CompletedTask;
        }
    }
}
