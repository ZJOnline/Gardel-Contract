using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class NewForeignInvasionConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 排行榜刷新间隔  </summary>
        public int rankingrefreshinterval;
        /// <summary> 恢复消耗  </summary>
        public List<List<int>> restoreconsume;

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
