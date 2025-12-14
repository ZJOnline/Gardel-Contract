using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistScheduleConfig : ConfigBase
    {
        /// <summary> 事件类型 * </summary>
        public int id;
        /// <summary> 结束生成小地图显示对象  </summary>
        public List<int> showinminimapwhenclosing;
        /// <summary> 事件名字  </summary>
        public int name;
        /// <summary> 事件描述  </summary>
        public int desc;
        /// <summary> 事件奖励展示  </summary>
        public List<List<int>> rewards;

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
