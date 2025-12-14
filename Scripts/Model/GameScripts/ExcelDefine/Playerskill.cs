using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class Playerskill : ConfigBase
    {
        /// <summary> 技能ID * </summary>
        public int id;
        /// <summary> 技能名称  </summary>
        public int name;
        /// <summary> 技能图标ID  </summary>
        public string skillres;
        /// <summary> 解锁等级  </summary>
        public int unlock;
        /// <summary> 技能描述  </summary>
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
