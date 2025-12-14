using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class GrowthTrack : ConfigBase
    {
        /// <summary> 任务组序号 * </summary>
        public int id;
        /// <summary> 任务列表  </summary>
        public List<int> missionlist;
        /// <summary> 任务类型  </summary>
        public int growthtracktype;
        /// <summary> 分组数量  </summary>
        public int groupnum;
        /// <summary> 大奖的图片宣传图片（大奖默认为最后一个）  </summary>
        public string bigrewardicon;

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
