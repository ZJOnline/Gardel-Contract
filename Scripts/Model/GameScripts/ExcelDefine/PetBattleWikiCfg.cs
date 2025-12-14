using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetBattleWikiCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 显示等级  </summary>
        public int showlevelname;
        /// <summary> 需要宠物  </summary>
        public List<List<int>> needpet;
        /// <summary> 效果名称  </summary>
        public int effectname;
        /// <summary> 描述  </summary>
        public int tip;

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
