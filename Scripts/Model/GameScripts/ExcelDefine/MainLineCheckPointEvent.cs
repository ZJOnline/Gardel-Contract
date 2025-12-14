using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineCheckPointEvent : ConfigBase
    {
        /// <summary> Id * </summary>
        public int id;
        /// <summary> 地图Id  </summary>
        public int mapid;
        /// <summary> 事件Id  </summary>
        public int eventid;
        /// <summary> 条件类型  </summary>
        public int effectcondition;
        /// <summary> 事件参数  </summary>
        public string parameter;
        /// <summary> 第一次播放时机  </summary>
        public int playtime;
        /// <summary> 切换动画播放的时机  </summary>
        public int playtime2;
        /// <summary> 特效  </summary>
        public string effectname;
        /// <summary> 播放前是否移动到指定特效位置  </summary>
        public bool ismove;
        /// <summary> 特效持续时间  </summary>
        public float effecttime;
        /// <summary> spine创建的位置  </summary>
        public string spinepos;
        /// <summary> 移动到位置  </summary>
        public string posxy;
        /// <summary> 是否在节点前面  </summary>
        public bool isfront;
        /// <summary> 切换是否特效  </summary>
        public int effecttype;
        /// <summary> 恢复的动画状态  </summary>
        public string recoveryeffect;
        /// <summary> 中间过渡动画  </summary>
        public string transitioneffect;
        /// <summary> 过渡动画持续时间  </summary>
        public float transitiontime;
        /// <summary> 切换动画的名字  </summary>
        public string endname;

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
