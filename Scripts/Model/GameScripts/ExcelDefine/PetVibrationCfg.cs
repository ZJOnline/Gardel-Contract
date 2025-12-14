using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetVibrationCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 需要宠物  </summary>
        public List<List<int>> needpet;
        /// <summary> 增加buff  </summary>
        public List<int> bufflist;
        /// <summary> 描述  </summary>
        public int name;
        /// <summary> 技能图标  </summary>
        public string icon;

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
