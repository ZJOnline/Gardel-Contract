using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetVibrationCfg : HotfixConfigBase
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

        /// <summary> 需要宠物  </summary>
        private bool isInit_needpet;
        private List<List<int>> _needpet;
        public List<List<int>> needpet
        {
            get
            {
                if (!isInit_needpet) { isInit_needpet = true; _needpet = GetIntList2("needpet"); }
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

        /// <summary> 技能图标  </summary>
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
