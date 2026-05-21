
namespace ET
{
    [ActorMessageHandler]
    internal class C2M_TestActorLocationMessageHandler : AMActorLocationHandler<Unit, C2M_TestActorLocationMessage>
    {
        protected override async ETTask Run(Unit unit, C2M_TestActorLocationMessage message)
        {
           Log.Warning(message.Content);//打印的信息是TestActorMessage；

            MessageHelper.SendToClient(unit, new M2C_TestActorMeassage() { Content = "这是Map服务器发送的消息" });//给客户端发送消息；

            await ETTask.CompletedTask;
        }
    }
}
