

using System.Collections.Generic;
using System.Numerics;

namespace ET
{
    public partial class UnitConfig
    {
        public Vector3 TestValue { get; set; }
    }


    public class TestVector3
    {
        public Vector3 TestValue { get; set; }
    }


    public partial class UnitConfigCategory
    {
        public List<TestVector3> TestValuesList { get; set; } = new List<TestVector3>();



        public override void AfterEndInit()
        {
            base.AfterEndInit();

            foreach(var info in this.dict.Values)
            {
                for(int i = 0; i < info.Position.Length; i++)
                {
                    info.TestValue = new Vector3(info.Position[i], info.Height, info.Weight);
                 //   Log.Debug(info.TestValue.ToString());
                }
               

                TestValuesList.Add(new TestVector3() {TestValue = info.TestValue});
                
            }
        }

        public UnitConfig GetUnitConfigByHeight(int Height)
        {
            UnitConfig unitConfig = null;

            foreach(var info in this.dict.Values)
            {
                if (info.Height == Height)//如果传入的位置参数和配置表中的位置相同，则返回该配置表信息
                {
                    unitConfig = info;
                    break;
                }

            }


            return unitConfig;
        }


    }
}
