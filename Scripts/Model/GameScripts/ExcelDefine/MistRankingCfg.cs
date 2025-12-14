using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistRankingCfg : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int type;
        /// <summary> 排行榜名字  </summary>
        public int name;
        /// <summary> 数量单位名称  </summary>
        public int numbername;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "type":
					return type;
				default:
					return null;
			}
		}
    }
}
