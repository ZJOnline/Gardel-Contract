using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightMakeStarType : ConfigBase
    {
        /// <summary> 战斗星数评级ID * </summary>
        public int id;
        /// <summary> 显示文字  </summary>
        public int desc;
        /// <summary> 评级类型  </summary>
        public int type;
        /// <summary> 评级参数  </summary>
        public int param;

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
