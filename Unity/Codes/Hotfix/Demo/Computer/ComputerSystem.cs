

namespace ET
{
    public class ComputerAwakeSystem: AwakeSystem<Computer>
    {
        public override void Awake(Computer self)
        {
           Log.Debug("ComputerAwakeSystem Computer！！！");
        }
    }

    //public class ComputerUpdateSystem : UpdateSystem<Computer>
    //{
    //    public override void Update(Computer self)
    //    {
    //        Log.Debug("ComputerSystemUpdata");
    //    }
    //}

    public class ComputerDestroySystem : DestroySystem<Computer>
    {
        public override void Destroy(Computer self)
        {
            Log.Debug("ComputerSystemDestroy");
        }
    }



    public static class  ComputerSystem
    {
        public static void Start(this Computer self)
        {
            Log.Debug("ComputerSystem Computer Start");

            self.GetComponent<PCCaseComponent>().StartPower();
            self.GetComponent<MouseComponent>().StartMouse();
            self.GetComponent<KeyBordComponent>().StartKeyBoard();
            self.GetComponent<MonitorsComponent>().StartMonitors();
        }

    }
}
