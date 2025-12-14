using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ResourceCopy : HotfixConfigBase
    {
        /// <summary> 序号 * </summary>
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

        /// <summary> 副本类型  </summary>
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

        /// <summary> 类型内关卡Id  </summary>
        private bool isInit_typepassindex;
        private int _typepassindex;
        public int typepassindex
        {
            get
            {
                if (!isInit_typepassindex) { isInit_typepassindex = true; _typepassindex = GetInt("typepassindex"); }
                return _typepassindex;
            }
        }

        /// <summary> 解锁等级  </summary>
        private bool isInit_unlocklv;
        private int _unlocklv;
        public int unlocklv
        {
            get
            {
                if (!isInit_unlocklv) { isInit_unlocklv = true; _unlocklv = GetInt("unlocklv"); }
                return _unlocklv;
            }
        }

        /// <summary> 阵容Id  </summary>
        private bool isInit_fightmakeid;
        private int _fightmakeid;
        public int fightmakeid
        {
            get
            {
                if (!isInit_fightmakeid) { isInit_fightmakeid = true; _fightmakeid = GetInt("fightmakeid"); }
                return _fightmakeid;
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
