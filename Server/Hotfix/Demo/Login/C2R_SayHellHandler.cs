
using ET;
using System.Diagnostics;


[MessageHandler]
public class C2R_SayHellHandler : AMHandler<C2R_SayHello>
{
    protected override async void Run(Session session, C2R_SayHello message)
    {
        Log.Debug($"C2R_SayHellHandler: {message.Hello}");

        session.Send(new R2C_SayGodBye() { GodBye = "GodBye" });

        await ETTask.CompletedTask;
    }
}
