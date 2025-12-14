using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PointCopyOpenTime : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 开始时间  </summary>
        public List<int> starttime;
        /// <summary> 结束时间  </summary>
        public List<int> endtime;
        /// <summary> 副本任务列  </summary>
        public List<int> fightlist;
        /// <summary> 积分任务列  </summary>
        public List<int> pointlist;
        /// <summary> 介绍  </summary>
        public int describ;
        /// <summary> 名称  </summary>
        public int name;
        /// <summary> 展示宠物形象ID  </summary>
        public int showpetid;
        /// <summary> 门票掉落  </summary>
        public List<int> dropticket;
        /// <summary> 副本额外文字描述(支持图片格式 ::图片名::)  </summary>
        public int extratext;
        /// <summary> 副本掉落奖励展示  </summary>
        public int showreward;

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
