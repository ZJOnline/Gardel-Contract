using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StoneRiftScience : ConfigBase
    {
        /// <summary> 科技id * </summary>
        public int id;
        /// <summary> 功能枚举  </summary>
        public int function;
        /// <summary> 等级参数  </summary>
        public List<int> levelprams;
        /// <summary> 科技提升效果描述1  </summary>
        public int skillupdesc1;
        /// <summary> 每级系数展示1  </summary>
        public List<List<string>> skillupparm1;
        /// <summary> 科技提升效果描述2  </summary>
        public int skillupdesc2;
        /// <summary> 每级系数展示2  </summary>
        public List<List<string>> skillupparm2;
        /// <summary> 科技提升效果描述2  </summary>
        public int skillupdesc3;
        /// <summary> 每级系数展示2  </summary>
        public List<List<string>> skillupparm3;
        /// <summary> 当前科技最高等级  </summary>
        public int maxlevel;
        /// <summary> 前置科技id和等级  </summary>
        public List<int> prveinfo;
        /// <summary> 解锁升级消耗  </summary>
        public List<int> studyconsume;
        /// <summary> 科技树位置坐标  </summary>
        public List<int> pos;
        /// <summary> 科技树技能名称  </summary>
        public int name;
        /// <summary> 功能介绍  </summary>
        public int desc;
        /// <summary> 科技资源  </summary>
        public string res;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
