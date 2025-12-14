using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetPowerWikiCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 名称  </summary>
        public int name;
        /// <summary> 图片  </summary>
        public string icon;
        /// <summary> 效果名称  </summary>
        public int effectname;
        /// <summary> 产出  </summary>
        public List<int> drops;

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
