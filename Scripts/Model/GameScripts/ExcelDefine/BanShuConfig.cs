using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BanShuConfig : ConfigBase
    {
        /// <summary> 抽卡次数限制  </summary>
        public int drawcardlimit;
        /// <summary> 远古祭坛次数  </summary>
        public int altarlimit;
        /// <summary> 觉醒次数  </summary>
        public int awakenlimit;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
