using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetBondConfig : ConfigBase
    {
        /// <summary> 宠物种族,羁绊阶段 * </summary>
        public string id;
        /// <summary> buffId  </summary>
        public int buffid;
        /// <summary> monsterBuffId  </summary>
        public int monsterbuffid;
        /// <summary> buff层数  </summary>
        public int buffcount;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary>   </summary>
        public int desc2;
        /// <summary>   </summary>
        public int desc3;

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
