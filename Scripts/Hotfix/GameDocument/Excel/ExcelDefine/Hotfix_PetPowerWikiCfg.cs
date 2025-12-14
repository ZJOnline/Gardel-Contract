using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetPowerWikiCfg : HotfixConfigBase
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

        /// <summary> 名称  </summary>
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

        /// <summary> 图片  </summary>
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

        /// <summary> 效果名称  </summary>
        private bool isInit_effectname;
        private int _effectname;
        public int effectname
        {
            get
            {
                if (!isInit_effectname) { isInit_effectname = true; _effectname = GetInt("effectname"); }
                return _effectname;
            }
        }

        /// <summary> 产出  </summary>
        private bool isInit_drops;
        private List<int> _drops;
        public List<int> drops
        {
            get
            {
                if (!isInit_drops) { isInit_drops = true; _drops = GetIntList("drops"); }
                return _drops;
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
