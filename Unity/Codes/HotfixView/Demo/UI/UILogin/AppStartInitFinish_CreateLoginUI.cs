

using System.Threading.Tasks;
using UnityEngine;

namespace ET
{
    public class AppStartInitFinish_CreateLoginUI : AEvent<EventType.AppStartInitFinish>
    {
        protected override void Run(EventType.AppStartInitFinish args)
        {
            UIHelper.Create(args.ZoneScene, UIType.UILogin, UILayer.Mid).Coroutine();
            Computer computer = args.ZoneScene.AddChild<Computer>();
            Game.EventSystem.PublishAsync(new EventType.InstallComputerAsync() { computer = computer }).Coroutine();//异步发布安装电脑事件，等待所有安装完成后再继续执行后续代码


            ETCancellationToken cancellationToken = new ETCancellationToken();
            Test(Vector3.zero,cancellationToken).Coroutine();
            
            cancellationToken.Cancel();//取消等待，触发取消事件，停止等待
        }


        public async ETTask Test(Vector3 postion, ETCancellationToken cancellationToken)
        {


           Log.Debug("MoveStart！！");
           bool isture= await TimerComponent.Instance.WaitAsync(1000, cancellationToken);

            if(isture)
            {
                Log.Debug("Move over!!");
            }
            else
            {
                Log.Debug("MoveError!!");
            }
        }
    }
}
