using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistEliteMonsterConfig : ConfigBase
    {
        /// <summary> Id * </summary>
        public int id;
        /// <summary> 随机奖励信息  </summary>
        public List<List<int>> radnombattlereward;
        /// <summary> 小地图显示的图标  </summary>
        public string miniicon;
        /// <summary> 精英怪描述  </summary>
        public int desc;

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
