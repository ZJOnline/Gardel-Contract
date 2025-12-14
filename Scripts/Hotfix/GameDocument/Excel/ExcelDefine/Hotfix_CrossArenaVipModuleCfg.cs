using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaVipModuleCfg : HotfixConfigBase
    {
        /// <summary> 特权模块id  </summary>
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

        /// <summary> 特权等级  </summary>
        private bool isInit_viplvl;
        private int _viplvl;
        public int viplvl
        {
            get
            {
                if (!isInit_viplvl) { isInit_viplvl = true; _viplvl = GetInt("viplvl"); }
                return _viplvl;
            }
        }

        /// <summary> 特权图标  </summary>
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

        /// <summary> 特权模板名字  </summary>
        private bool isInit_modulename;
        private int _modulename;
        public int modulename
        {
            get
            {
                if (!isInit_modulename) { isInit_modulename = true; _modulename = GetInt("modulename"); }
                return _modulename;
            }
        }

        /// <summary> 描述  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
