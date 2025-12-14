using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class KeyNodeConfig : ConfigBase
    {
        /// <summary> 关键节点id * </summary>
        public int id;
        /// <summary> 主线节点  </summary>
        public int mainlinenodeid;
        /// <summary> 完成奖励  </summary>
        public List<List<int>> reward;
        /// <summary> 任务id  </summary>
        public List<int> missionids;
        /// <summary> 任务图片  </summary>
        public string icon;
        /// <summary> 任务背景描述  </summary>
        public int desc;
        /// <summary> 目标提示  </summary>
        public int tip;
        /// <summary> 关卡所属章节  </summary>
        public int mainlinemissionid;
        /// <summary> 剧情回顾  </summary>
        public int plotreview;
        /// <summary> 标题名字  </summary>
        public int title;
        /// <summary> 奖励icon  </summary>
        public int rewardicon;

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
