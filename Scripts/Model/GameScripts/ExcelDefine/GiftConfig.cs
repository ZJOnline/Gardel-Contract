using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class GiftConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 活动名称  </summary>
        public int name;
        /// <summary> 活动icon  </summary>
        public string icon;
        /// <summary> 活动描述  </summary>
        public int desc;
        /// <summary> 开始时间戳  </summary>
        public int begintime;
        /// <summary> 结束时间戳  </summary>
        public int endtime;
        /// <summary> 展示结束时间  </summary>
        public int displayendtime;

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
