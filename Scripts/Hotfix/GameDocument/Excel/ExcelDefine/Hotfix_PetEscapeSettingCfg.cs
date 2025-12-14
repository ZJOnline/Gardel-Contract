using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetEscapeSettingCfg : HotfixConfigBase
    {
        /// <summary> id * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 最大生命  </summary>
        private bool isInit_maxlife;
        private int _maxlife;
        public int maxlife
        {
            get
            {
                if (!isInit_maxlife) { isInit_maxlife = true; _maxlife = GetInt("maxlife"); }
                return _maxlife;
            }
        }

        /// <summary> 无敌时间(毫秒)  </summary>
        private bool isInit_invincibletime;
        private int _invincibletime;
        public int invincibletime
        {
            get
            {
                if (!isInit_invincibletime) { isInit_invincibletime = true; _invincibletime = GetInt("invincibletime"); }
                return _invincibletime;
            }
        }

        /// <summary> 关键帧同步时间(毫秒)  </summary>
        private bool isInit_updateframetime;
        private int _updateframetime;
        public int updateframetime
        {
            get
            {
                if (!isInit_updateframetime) { isInit_updateframetime = true; _updateframetime = GetInt("updateframetime"); }
                return _updateframetime;
            }
        }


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
