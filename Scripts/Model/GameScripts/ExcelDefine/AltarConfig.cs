using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class AltarConfig : ConfigBase
    {
        /// <summary> 祭坛id * </summary>
        public int id;
        /// <summary> 祭坛名字  </summary>
        public int name;
        /// <summary> 祭坛消耗  </summary>
        public List<int> price;
        /// <summary> 祭坛icon  </summary>
        public string icon;
        /// <summary> 抽卡几率  </summary>
        public List<List<int>> probabilitydesc;
        /// <summary> 保底抽次  </summary>
        public int mustgetdrawtimes;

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
