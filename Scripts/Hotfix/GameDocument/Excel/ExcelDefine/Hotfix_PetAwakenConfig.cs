using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetAwakenConfig : HotfixConfigBase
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

        /// <summary> 觉醒类型  </summary>
        private bool isInit_awaketype;
        private int _awaketype;
        public int awaketype
        {
            get
            {
                if (!isInit_awaketype) { isInit_awaketype = true; _awaketype = GetInt("awaketype"); }
                return _awaketype;
            }
        }

        /// <summary> 宠物定位  </summary>
        private bool isInit_orientation;
        private int _orientation;
        public int orientation
        {
            get
            {
                if (!isInit_orientation) { isInit_orientation = true; _orientation = GetInt("orientation"); }
                return _orientation;
            }
        }

        /// <summary> 觉醒等级  </summary>
        private bool isInit_uplvl;
        private int _uplvl;
        public int uplvl
        {
            get
            {
                if (!isInit_uplvl) { isInit_uplvl = true; _uplvl = GetInt("uplvl"); }
                return _uplvl;
            }
        }

        /// <summary> 宠物等级  </summary>
        private bool isInit_petlvl;
        private int _petlvl;
        public int petlvl
        {
            get
            {
                if (!isInit_petlvl) { isInit_petlvl = true; _petlvl = GetInt("petlvl"); }
                return _petlvl;
            }
        }

        /// <summary> 累计属性变化  </summary>
        private bool isInit_properties;
        private List<List<int>> _properties;
        public List<List<int>> properties
        {
            get
            {
                if (!isInit_properties) { isInit_properties = true; _properties = GetIntList2("properties"); }
                return _properties;
            }
        }

        /// <summary> 当前升级经验  </summary>
        private bool isInit_needexp;
        private int _needexp;
        public int needexp
        {
            get
            {
                if (!isInit_needexp) { isInit_needexp = true; _needexp = GetInt("needexp"); }
                return _needexp;
            }
        }

        /// <summary> 累积经验  </summary>
        private bool isInit_cumuexp;
        private int _cumuexp;
        public int cumuexp
        {
            get
            {
                if (!isInit_cumuexp) { isInit_cumuexp = true; _cumuexp = GetInt("cumuexp"); }
                return _cumuexp;
            }
        }

        /// <summary> 千分比展示  </summary>
        private bool isInit_addpercentage;
        private List<List<int>> _addpercentage;
        public List<List<int>> addpercentage
        {
            get
            {
                if (!isInit_addpercentage) { isInit_addpercentage = true; _addpercentage = GetIntList2("addpercentage"); }
                return _addpercentage;
            }
        }

        /// <summary> 总觉醒升级消耗  </summary>
        private bool isInit_upconsume;
        private List<List<int>> _upconsume;
        public List<List<int>> upconsume
        {
            get
            {
                if (!isInit_upconsume) { isInit_upconsume = true; _upconsume = GetIntList2("upconsume"); }
                return _upconsume;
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
