using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarSkillConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 技能ID  </summary>
        private bool isInit_skillid;
        private int _skillid;
        public int skillid
        {
            get
            {
                if (!isInit_skillid) { isInit_skillid = true; _skillid = GetInt("skillid"); }
                return _skillid;
            }
        }

        /// <summary> 技能等级  </summary>
        private bool isInit_skilllevel;
        private int _skilllevel;
        public int skilllevel
        {
            get
            {
                if (!isInit_skilllevel) { isInit_skilllevel = true; _skilllevel = GetInt("skilllevel"); }
                return _skilllevel;
            }
        }

        /// <summary> 对应Buff  </summary>
        private bool isInit_buffid;
        private int _buffid;
        public int buffid
        {
            get
            {
                if (!isInit_buffid) { isInit_buffid = true; _buffid = GetInt("buffid"); }
                return _buffid;
            }
        }

        /// <summary> SkillIcon  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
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
