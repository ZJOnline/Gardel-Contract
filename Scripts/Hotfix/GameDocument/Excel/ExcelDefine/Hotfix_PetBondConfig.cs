using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetBondConfig : HotfixConfigBase
    {
        /// <summary> 宠物种族,羁绊阶段 * </summary>
        private bool isInit_id;
        private string _id;
        public string id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetString("id"); }
                return _id;
            }
        }

        /// <summary> buffId  </summary>
        private bool isInit_buffid;
        private int _buffid;
        public int buffid
        {
            get
            {
                if (!isInit_buffid) { isInit_buffid = true; _buffid = GetInt("buffid"); }
                return _buffid;
            }
        }

        /// <summary> monsterBuffId  </summary>
        private bool isInit_monsterbuffid;
        private int _monsterbuffid;
        public int monsterbuffid
        {
            get
            {
                if (!isInit_monsterbuffid) { isInit_monsterbuffid = true; _monsterbuffid = GetInt("monsterbuffid"); }
                return _monsterbuffid;
            }
        }

        /// <summary> buff层数  </summary>
        private bool isInit_buffcount;
        private int _buffcount;
        public int buffcount
        {
            get
            {
                if (!isInit_buffcount) { isInit_buffcount = true; _buffcount = GetInt("buffcount"); }
                return _buffcount;
            }
        }

        /// <summary> 描述  </summary>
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

        /// <summary>   </summary>
        private bool isInit_desc2;
        private int _desc2;
        public int desc2
        {
            get
            {
                if (!isInit_desc2) { isInit_desc2 = true; _desc2 = GetInt("desc2"); }
                return _desc2;
            }
        }

        /// <summary>   </summary>
        private bool isInit_desc3;
        private int _desc3;
        public int desc3
        {
            get
            {
                if (!isInit_desc3) { isInit_desc3 = true; _desc3 = GetInt("desc3"); }
                return _desc3;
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
