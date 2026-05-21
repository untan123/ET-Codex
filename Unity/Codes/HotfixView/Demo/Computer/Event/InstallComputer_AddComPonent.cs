using ET.EventType;

namespace ET
{
    public  class InstallComputer_AddComPonent: AEvent<EventType.InstallComputer>
     {
         protected override void Run(InstallComputer args)
         {
            Computer computer = args.computer;
            computer.AddComponent<MouseComponent>();
            computer.AddComponent<KeyBordComponent>();
            computer.AddComponent<MonitorsComponent>();
            computer.AddComponent<PCCaseComponent>();

        }
    
    }
}
