using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class HelpPetCfg : ConfigBase
    {
        /// <summary> id * </summary>
        public string id;
        /// <summary> 宠物id  </summary>
        public int petcfgid;
        /// <summary> 品质  </summary>
        public int rarity;
        /// <summary> 等级  </summary>
        public int level;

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
