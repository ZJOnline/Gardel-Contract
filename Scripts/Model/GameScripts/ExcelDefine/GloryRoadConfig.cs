using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class GloryRoadConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 红包掉落持续时间  </summary>
        public int redbagdropduration;
        /// <summary> 红包最大个数  </summary>
        public int redbagmaxcount;
        /// <summary> 竞猜评论长度限制  </summary>
        public int betflymsgmaxweight;
        /// <summary> 弹幕发送间隔时间  </summary>
        public int commentsendinterval;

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
