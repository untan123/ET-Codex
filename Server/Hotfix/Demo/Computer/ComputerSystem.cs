

namespace ET
{
    public static class  ComputerSystem
    {
        public static void Start(this Computer self)
        {
            Log.Debug("ComputerSystem Computer");

            self.GetComponent<PCCaseComponent>().StartPower();
            self.GetComponent<MouseComponent>().StartMouse();
            self.GetComponent<KeyBordComponent>().StartKeyBoard();
            self.GetComponent<MonitorsComponent>().StartMonitors();
        }

    }
}
