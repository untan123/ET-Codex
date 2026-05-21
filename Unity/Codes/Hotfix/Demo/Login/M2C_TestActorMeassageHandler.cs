
namespace ET
{
    [MessageHandler]
    internal class M2C_TestActorMeassageHandler : AMHandler<M2C_TestActorMeassage>
    {
        protected override void Run(Session session, M2C_TestActorMeassage message)
        {
            Log.Debug(message.Content);
        }
    }
}
