using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistSeasonConfig : ConfigBase
    {
        /// <summary> 赛季id * </summary>
        public int id;
        /// <summary> 名称  </summary>
        public string name;
        /// <summary> 开始时间  </summary>
        public string starttime;
        /// <summary> 结束时间  </summary>
        public string endtime;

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
