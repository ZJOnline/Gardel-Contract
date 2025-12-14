using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistWordMapInfoConfig : ConfigBase
    {
        /// <summary> 地图ID * </summary>
        public int mapid;
        /// <summary> 地图名称  </summary>
        public int name;
        /// <summary> 显示的图片  </summary>
        public string res;
        /// <summary> 解锁时显示的图片  </summary>
        public string unlockicon;
        /// <summary> 每层目标任务  </summary>
        public List<int> targetmission;
        /// <summary> 地图产出  </summary>
        public List<List<int>> showreward;
        /// <summary> 解锁条件  </summary>
        public List<int> unlockcondition;
        /// <summary> 地图要素  </summary>
        public List<int> mapelements;
        /// <summary> 完成奖励  </summary>
        public List<List<int>> finishreward;
        /// <summary> 扫荡奖励  </summary>
        public List<List<int>> sweepreward;
        /// <summary> 扫荡消耗  </summary>
        public List<List<int>> sweepconsume;
        /// <summary> 开启的玩法活动  </summary>
        public List<int> openactivit;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mapid":
					return mapid;
				default:
					return null;
			}
		}
    }
}
