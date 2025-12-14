using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_StoneRiftMine : HotfixConfigBase
    {
        /// <summary> 矿id * </summary>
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

        /// <summary> 矿类型(1:普通矿2：高级矿)  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 单位时间产出  </summary>
        private bool isInit_output;
        private List<List<int>> _output;
        public List<List<int>> output
        {
            get
            {
                if (!isInit_output) { isInit_output = true; _output = GetIntList2("output"); }
                return _output;
            }
        }

        /// <summary> 解锁条件  </summary>
        private bool isInit_unlockcondition;
        private int _unlockcondition;
        public int unlockcondition
        {
            get
            {
                if (!isInit_unlockcondition) { isInit_unlockcondition = true; _unlockcondition = GetInt("unlockcondition"); }
                return _unlockcondition;
            }
        }

        /// <summary> 解锁条件文字配置  </summary>
        private bool isInit_unlockdesc;
        private int _unlockdesc;
        public int unlockdesc
        {
            get
            {
                if (!isInit_unlockdesc) { isInit_unlockdesc = true; _unlockdesc = GetInt("unlockdesc"); }
                return _unlockdesc;
            }
        }

        /// <summary> 矿显示资源  </summary>
        private bool isInit_resname;
        private string _resname;
        public string resname
        {
            get
            {
                if (!isInit_resname) { isInit_resname = true; _resname = GetString("resname"); }
                return _resname;
            }
        }

        /// <summary> 矿名字  </summary>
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

        /// <summary> 解锁消耗  </summary>
        private bool isInit_unlockconsume;
        private List<int> _unlockconsume;
        public List<int> unlockconsume
        {
            get
            {
                if (!isInit_unlockconsume) { isInit_unlockconsume = true; _unlockconsume = GetIntList("unlockconsume"); }
                return _unlockconsume;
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
