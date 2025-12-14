using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MatchArenaSeasonConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 开启时间  </summary>
        public string starttime;
        /// <summary> 结束时间  </summary>
        public string endtime;
        /// <summary> 赛季跨服排行榜结算奖励  </summary>
        public List<int> crossrankingrewards;
        /// <summary> 赛季限定显示特效  </summary>
        public string limitrewardeffect;
        /// <summary> 赛季限定图片名字  </summary>
        public string limitrewardname;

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
