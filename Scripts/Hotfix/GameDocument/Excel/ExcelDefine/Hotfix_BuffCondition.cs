using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BuffCondition : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 生效种族  </summary>
        private bool isInit_pettype;
        private int _pettype;
        public int pettype
        {
            get
            {
                if (!isInit_pettype) { isInit_pettype = true; _pettype = GetInt("pettype"); }
                return _pettype;
            }
        }

        /// <summary> 生效职业  </summary>
        private bool isInit_petclass;
        private int _petclass;
        public int petclass
        {
            get
            {
                if (!isInit_petclass) { isInit_petclass = true; _petclass = GetInt("petclass"); }
                return _petclass;
            }
        }

        /// <summary> 前几个上场的宠物生效  </summary>
        private bool isInit_onbattleindex;
        private int _onbattleindex;
        public int onbattleindex
        {
            get
            {
                if (!isInit_onbattleindex) { isInit_onbattleindex = true; _onbattleindex = GetInt("onbattleindex"); }
                return _onbattleindex;
            }
        }

        /// <summary> 释放者唯一  </summary>
        private bool isInit_uniqueattacker;
        private bool _uniqueattacker;
        public bool uniqueattacker
        {
            get
            {
                if (!isInit_uniqueattacker) { isInit_uniqueattacker = true; _uniqueattacker = GetBool("uniqueattacker"); }
                return _uniqueattacker;
            }
        }

        /// <summary> 是否只能对Boss生效  </summary>
        private bool isInit_isonlyboss;
        private bool _isonlyboss;
        public bool isonlyboss
        {
            get
            {
                if (!isInit_isonlyboss) { isInit_isonlyboss = true; _isonlyboss = GetBool("isonlyboss"); }
                return _isonlyboss;
            }
        }

        /// <summary> 多少秒内只能添加一次buff  </summary>
        private bool isInit_cd;
        private int _cd;
        public int cd
        {
            get
            {
                if (!isInit_cd) { isInit_cd = true; _cd = GetInt("cd"); }
                return _cd;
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
