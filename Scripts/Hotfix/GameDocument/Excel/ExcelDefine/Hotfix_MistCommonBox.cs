using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistCommonBox : HotfixConfigBase
    {
        /// <summary> 序号（ImageId） * </summary>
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

        /// <summary> 名字色值  </summary>
        private bool isInit_namecolor;
        private string _namecolor;
        public string namecolor
        {
            get
            {
                if (!isInit_namecolor) { isInit_namecolor = true; _namecolor = GetString("namecolor"); }
                return _namecolor;
            }
        }

        /// <summary> 宝箱预制件名字  </summary>
        private bool isInit_prefabname;
        private string _prefabname;
        public string prefabname
        {
            get
            {
                if (!isInit_prefabname) { isInit_prefabname = true; _prefabname = GetString("prefabname"); }
                return _prefabname;
            }
        }

        /// <summary> 复活倒计时特效（底）  </summary>
        private bool isInit_reborncdbottomeffect;
        private string _reborncdbottomeffect;
        public string reborncdbottomeffect
        {
            get
            {
                if (!isInit_reborncdbottomeffect) { isInit_reborncdbottomeffect = true; _reborncdbottomeffect = GetString("reborncdbottomeffect"); }
                return _reborncdbottomeffect;
            }
        }

        /// <summary> 复活倒计时特效（顶）  </summary>
        private bool isInit_reborncdtopeffect;
        private string _reborncdtopeffect;
        public string reborncdtopeffect
        {
            get
            {
                if (!isInit_reborncdtopeffect) { isInit_reborncdtopeffect = true; _reborncdtopeffect = GetString("reborncdtopeffect"); }
                return _reborncdtopeffect;
            }
        }

        /// <summary> 地图上的小图标  </summary>
        private bool isInit_miniicon;
        private string _miniicon;
        public string miniicon
        {
            get
            {
                if (!isInit_miniicon) { isInit_miniicon = true; _miniicon = GetString("miniicon"); }
                return _miniicon;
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
