
using System.Diagnostics;

namespace ET
{
    [MessageHandler]
    public class R2C_SayGoodByeHandler : AMHandler<R2C_SayGodBye>
    {
        protected override void  Run(Session session, R2C_SayGodBye message)
        {
          Log.Debug(message.GodBye);
        }
    }
}
