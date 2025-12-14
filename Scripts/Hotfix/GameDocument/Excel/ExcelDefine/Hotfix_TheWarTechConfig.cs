using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarTechConfig : HotfixConfigBase
    {
        /// <summary> ID主键 * </summary>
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

        /// <summary> 职业  </summary>
        private bool isInit_race;
        private int _race;
        public int race
        {
            get
            {
                if (!isInit_race) { isInit_race = true; _race = GetInt("race"); }
                return _race;
            }
        }

        /// <summary> 科技等级  </summary>
        private bool isInit_level;
        private int _level;
        public int level
        {
            get
            {
                if (!isInit_level) { isInit_level = true; _level = GetInt("level"); }
                return _level;
            }
        }

        /// <summary> 科技附加BuffId  </summary>
        private bool isInit_basebuffid;
        private List<int> _basebuffid;
        public List<int> basebuffid
        {
            get
            {
                if (!isInit_basebuffid) { isInit_basebuffid = true; _basebuffid = GetIntList("basebuffid"); }
                return _basebuffid;
            }
        }

        /// <summary> 科技提供技能  </summary>
        private bool isInit_skilllist;
        private List<List<int>> _skilllist;
        public List<List<int>> skilllist
        {
            get
            {
                if (!isInit_skilllist) { isInit_skilllist = true; _skilllist = GetIntList2("skilllist"); }
                return _skilllist;
            }
        }

        /// <summary> 科技指定要装备的道具质量  </summary>
        private bool isInit_needquality;
        private int _needquality;
        public int needquality
        {
            get
            {
                if (!isInit_needquality) { isInit_needquality = true; _needquality = GetInt("needquality"); }
                return _needquality;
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
