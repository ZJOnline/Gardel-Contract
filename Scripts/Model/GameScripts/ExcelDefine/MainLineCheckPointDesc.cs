using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineCheckPointDesc : ConfigBase
    {
        /// <summary> 关卡Id * </summary>
        public int id;
        /// <summary> 关卡所属章节  </summary>
        public int mainlinemissionid;
        /// <summary> 关卡标题  </summary>
        public int title;
        /// <summary> 关卡内节点  </summary>
        public List<int> nodelist;
        /// <summary> 完成奖励  </summary>
        public int finishedreward;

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
