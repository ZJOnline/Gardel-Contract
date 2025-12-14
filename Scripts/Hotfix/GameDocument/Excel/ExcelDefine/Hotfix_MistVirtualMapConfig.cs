using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistVirtualMapConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
        private bool isInit_unitid;
        private int _unitid;
        public int unitid
        {
            get
            {
                if (!isInit_unitid) { isInit_unitid = true; _unitid = GetInt("unitid"); }
                return _unitid;
            }
        }

        /// <summary> 位置  </summary>
        private bool isInit_pos;
        private List<int> _pos;
        public List<int> pos
        {
            get
            {
                if (!isInit_pos) { isInit_pos = true; _pos = GetIntList("pos"); }
                return _pos;
            }
        }

        /// <summary> 出生延时(秒)  </summary>
        private bool isInit_delayborntime;
        private int _delayborntime;
        public int delayborntime
        {
            get
            {
                if (!isInit_delayborntime) { isInit_delayborntime = true; _delayborntime = GetInt("delayborntime"); }
                return _delayborntime;
            }
        }

        /// <summary> 类型(MistUnitTypeEnum)  </summary>
        private bool isInit_unittype;
        private int _unittype;
        public int unittype
        {
            get
            {
                if (!isInit_unittype) { isInit_unittype = true; _unittype = GetInt("unittype"); }
                return _unittype;
            }
        }

        /// <summary> 朝向  </summary>
        private bool isInit_toward;
        private List<int> _toward;
        public List<int> toward
        {
            get
            {
                if (!isInit_toward) { isInit_toward = true; _toward = GetIntList("toward"); }
                return _toward;
            }
        }

        /// <summary> 属性  </summary>
        private bool isInit_properties;
        private List<List<long>> _properties;
        public List<List<long>> properties
        {
            get
            {
                if (!isInit_properties) { isInit_properties = true; _properties = GetLongList2("properties"); }
                return _properties;
            }
        }

        /// <summary> 触发属性  </summary>
        private bool isInit_triggerprop;
        private List<List<int>> _triggerprop;
        public List<List<int>> triggerprop
        {
            get
            {
                if (!isInit_triggerprop) { isInit_triggerprop = true; _triggerprop = GetIntList2("triggerprop"); }
                return _triggerprop;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "unitid":
					return unitid;
				default:
					return null;
			}
		}
    }
}
