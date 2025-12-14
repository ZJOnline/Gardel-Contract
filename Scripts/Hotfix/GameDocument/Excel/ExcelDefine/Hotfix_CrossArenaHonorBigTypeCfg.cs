using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaHonorBigTypeCfg : HotfixConfigBase
    {
        /// <summary> 分组 * </summary>
        private bool isInit_bigtype;
        private int _bigtype;
        public int bigtype
        {
            get
            {
                if (!isInit_bigtype) { isInit_bigtype = true; _bigtype = GetInt("bigtype"); }
                return _bigtype;
            }
        }

        /// <summary> 背景图  </summary>
        private bool isInit_bg;
        private string _bg;
        public string bg
        {
            get
            {
                if (!isInit_bg) { isInit_bg = true; _bg = GetString("bg"); }
                return _bg;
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

        /// <summary> 名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 名字图片  </summary>
        private bool isInit_nameimage;
        private string _nameimage;
        public string nameimage
        {
            get
            {
                if (!isInit_nameimage) { isInit_nameimage = true; _nameimage = GetString("nameimage"); }
                return _nameimage;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "bigtype":
					return bigtype;
				default:
					return null;
			}
		}
    }
}
