using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaHonorGroupCfg : ConfigBase
    {
        /// <summary> 分组 * </summary>
        public int group;
        /// <summary> 预制名  </summary>
        public string prefab;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 红点  </summary>
        public string redpointname;
        /// <summary> 分组包含的大分类  </summary>
        public List<int> bigtypelist;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "group":
					return group;
				default:
					return null;
			}
		}
    }
}
