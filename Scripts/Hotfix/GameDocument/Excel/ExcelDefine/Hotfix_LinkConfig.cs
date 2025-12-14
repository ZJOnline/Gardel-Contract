using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_LinkConfig : HotfixConfigBase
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

        /// <summary> 需要宠物  </summary>
        private bool isInit_needpet;
        private List<int> _needpet;
        public List<int> needpet
        {
            get
            {
                if (!isInit_needpet) { isInit_needpet = true; _needpet = GetIntList("needpet"); }
                return _needpet;
            }
        }

        /// <summary> 增加buff  </summary>
        private bool isInit_bufflist;
        private List<int> _bufflist;
        public List<int> bufflist
        {
            get
            {
                if (!isInit_bufflist) { isInit_bufflist = true; _bufflist = GetIntList("bufflist"); }
                return _bufflist;
            }
        }

        /// <summary> 增加的固定战力  </summary>
        private bool isInit_fixfight;
        private List<int> _fixfight;
        public List<int> fixfight
        {
            get
            {
                if (!isInit_fixfight) { isInit_fixfight = true; _fixfight = GetIntList("fixfight"); }
                return _fixfight;
            }
        }

        /// <summary> 等级战力系数  </summary>
        private bool isInit_lvlfightfactor;
        private List<int> _lvlfightfactor;
        public List<int> lvlfightfactor
        {
            get
            {
                if (!isInit_lvlfightfactor) { isInit_lvlfightfactor = true; _lvlfightfactor = GetIntList("lvlfightfactor"); }
                return _lvlfightfactor;
            }
        }

        /// <summary> 描述  </summary>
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

        /// <summary> 背景图  </summary>
        private bool isInit_bgicon;
        private string _bgicon;
        public string bgicon
        {
            get
            {
                if (!isInit_bgicon) { isInit_bgicon = true; _bgicon = GetString("bgicon"); }
                return _bgicon;
            }
        }

        /// <summary> 人物图  </summary>
        private bool isInit_peticons;
        private List<string> _peticons;
        public List<string> peticons
        {
            get
            {
                if (!isInit_peticons) { isInit_peticons = true; _peticons = GetStringList("peticons"); }
                return _peticons;
            }
        }

        /// <summary> 人物位置  </summary>
        private bool isInit_petpos;
        private List<List<float>> _petpos;
        public List<List<float>> petpos
        {
            get
            {
                if (!isInit_petpos) { isInit_petpos = true; _petpos = GetFloatList2("petpos"); }
                return _petpos;
            }
        }

        /// <summary> 缩略图  </summary>
        private bool isInit_thumbnail;
        private string _thumbnail;
        public string thumbnail
        {
            get
            {
                if (!isInit_thumbnail) { isInit_thumbnail = true; _thumbnail = GetString("thumbnail"); }
                return _thumbnail;
            }
        }

        /// <summary> 解锁条件提示  </summary>
        private bool isInit_unlocktip;
        private int _unlocktip;
        public int unlocktip
        {
            get
            {
                if (!isInit_unlocktip) { isInit_unlocktip = true; _unlocktip = GetInt("unlocktip"); }
                return _unlocktip;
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
