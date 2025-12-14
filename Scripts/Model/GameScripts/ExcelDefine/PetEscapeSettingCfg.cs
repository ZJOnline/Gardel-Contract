using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetEscapeSettingCfg : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 最大生命  </summary>
        public int maxlife;
        /// <summary> 无敌时间(毫秒)  </summary>
        public int invincibletime;
        /// <summary> 关键帧同步时间(毫秒)  </summary>
        public int updateframetime;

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
