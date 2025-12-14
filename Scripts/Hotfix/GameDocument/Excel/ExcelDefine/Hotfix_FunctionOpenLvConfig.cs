using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FunctionOpenLvConfig : HotfixConfigBase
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

        /// <summary> 功能名称  </summary>
        private bool isInit_functionname;
        private int _functionname;
        public int functionname
        {
            get
            {
                if (!isInit_functionname) { isInit_functionname = true; _functionname = GetInt("functionname"); }
                return _functionname;
            }
        }

        /// <summary> 是否在主界面上播放开发特效  </summary>
        private bool isInit_iseffect;
        private bool _iseffect;
        public bool iseffect
        {
            get
            {
                if (!isInit_iseffect) { isInit_iseffect = true; _iseffect = GetBool("iseffect"); }
                return _iseffect;
            }
        }

        /// <summary> 功能图片  </summary>
        private bool isInit_res;
        private string _res;
        public string res
        {
            get
            {
                if (!isInit_res) { isInit_res = true; _res = GetString("res"); }
                return _res;
            }
        }

        /// <summary> 解锁类型  </summary>
        private bool isInit_unlocktype;
        private int _unlocktype;
        public int unlocktype
        {
            get
            {
                if (!isInit_unlocktype) { isInit_unlocktype = true; _unlocktype = GetInt("unlocktype"); }
                return _unlocktype;
            }
        }

        /// <summary> 解锁需要(与解锁类型对应)  </summary>
        private bool isInit_unlockneed;
        private int _unlockneed;
        public int unlockneed
        {
            get
            {
                if (!isInit_unlockneed) { isInit_unlockneed = true; _unlockneed = GetInt("unlockneed"); }
                return _unlockneed;
            }
        }

        /// <summary> 功能描述  </summary>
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
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
