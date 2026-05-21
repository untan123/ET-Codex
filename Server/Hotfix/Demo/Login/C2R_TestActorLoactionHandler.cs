
using System;
using System.Threading.Tasks;

namespace ET
{
    [ActorMessageHandler]
    public class C2R_TestActorLoactionHandler : AMActorLocationRpcHandler<Unit, C2M_TestActorLocationRequest, M2C_TestActorLocationResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_TestActorLocationRequest request, M2C_TestActorLocationResponse response, Action reply)
        {
            Log.Warning(request.Content);

            response.Content = "aaa";

            reply();
            await ETTask.CompletedTask;

        }
    }
}
