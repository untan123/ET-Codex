using ET.EventType;

namespace ET
{
    internal class InstallComputerAsync_AddComponent:AEventAsync<EventType.InstallComputerAsync>
     {
         protected async override  ETTask Run(InstallComputerAsync args)
         {
            Computer computer = args.computer;
            computer.AddComponent<MouseComponent>();
            computer.AddComponent<KeyBordComponent>();
            computer.AddComponent<MonitorsComponent>();
            computer.AddComponent<PCCaseComponent>();

            await TimerComponent.Instance.WaitAsync(3000);


            computer.Start();
        }
    }
    
}
